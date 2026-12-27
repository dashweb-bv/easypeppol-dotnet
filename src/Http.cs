using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace EasyPeppol;

/// <summary>Makes the requests of the client.</summary>
internal sealed class Http
{
    private const int MaxWaitSeconds = 60;

    // One for all clients, because each has connections of its own.
    private static readonly HttpClient Shared = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false,
        // So that it follows a change in the DNS.
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
    })
    {
        Timeout = Timeout.InfiniteTimeSpan,
    };

    internal static readonly JsonSerializerOptions Json = new()
    {
        TypeInfoResolver = JsonContext.Default.WithAddedModifier(AllowMissing),
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        // Without this, the + of base64 takes six characters. It is only unsafe in HTML.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static readonly JsonElement Empty = JsonElement.Parse("{}"u8);

    private readonly string _userAgent;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly HttpClient _client;
    private int _maxRetries;
    // Long enough to send large files over a slow connection.
    private TimeSpan _timeLimit = TimeSpan.FromMinutes(5);

    public Http(string userAgent, string? apiKey, EasyPeppolOptions options)
    {
        var key = apiKey?.Trim();
        if (!IsHeader(key))
        {
            throw new ArgumentException("apiKey is missing or not valid");
        }
        _userAgent = userAgent;
        _apiKey = key;
        _baseUrl = options.BaseUrl.AbsoluteUri.TrimEnd('/');
        _maxRetries = options.MaxRetries;
        _client = options.HttpClient ?? Shared;
    }

    /// <summary>The same, but it repeats nothing and waits for this time at most.</summary>
    public Http Once(TimeSpan timeLimit)
    {
        var http = (Http)MemberwiseClone();
        http._maxRetries = 0;
        http._timeLimit = timeLimit > TimeSpan.Zero ? timeLimit : TimeSpan.Zero;
        return http;
    }

    /// <summary>An ID for in a path. An empty one would call another route.</summary>
    public static string Id(string? value, string name) =>
        !string.IsNullOrEmpty(value) && value.All(letter => char.IsAsciiLetterOrDigit(letter) || letter is '_' or '-')
            ? value
            : throw new ArgumentException($"{name} is missing or not valid");

    /// <summary>The answer of the API, or an ApiException.</summary>
    public async Task<T> RequestAsync<T>(
        HttpMethod method,
        string route,
        IEnumerable<(string Name, object? Value)>? query = null,
        ApiObject? body = null,
        string? idempotencyKey = null,
        CancellationToken cancellationToken = default)
        where T : class
    {
        if (idempotencyKey is not null && !IsHeader(idempotencyKey))
        {
            throw new ArgumentException("IdempotencyKey is missing or not valid");
        }
        var given = string.Join('&', (query ?? [])
            .Where(one => one.Value is not null)
            .Select(one => $"{one.Name}={Uri.EscapeDataString(Text(one.Value!))}"));
        var url = new Uri($"{_baseUrl}{route}{(given == "" ? "" : "?")}{given}");
        // Here, so that every attempt sends the same.
        var json = body is null ? null : JsonSerializer.SerializeToUtf8Bytes(body, Json.GetTypeInfo(body.GetType()));

        for (var retries = 0; ; retries++)
        {
            // Never without content, because .NET can repeat such a request by itself.
            using var request = new HttpRequestMessage(method, url) { Content = new ByteArrayContent(json ?? []) };
            if (json is not null)
            {
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            }
            // The error of a header that .NET does not take would show the key.
            request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {_apiKey}");
            request.Headers.TryAddWithoutValidation("User-Agent", _userAgent);
            if (idempotencyKey is not null)
            {
                request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
            }
            using var response = await SendAsync(request, cancellationToken).ConfigureAwait(false);
            var retryAfter = response.Headers.RetryAfter?.Delta is { TotalSeconds: >= 1 } delta
                ? (int?)delta.TotalSeconds
                : null;
            // Only a request over a limit was certainly not carried out.
            if ((int)response.StatusCode != 429 || retries >= _maxRetries || retryAfter is null or > MaxWaitSeconds)
            {
                var content = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
                return Answer<T>(response, content, retryAfter);
            }
            await Task.Delay(TimeSpan.FromSeconds(retryAfter.Value), cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>The response with its whole content, within the time limit.</summary>
    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(_timeLimit);
        try
        {
            return await _client.SendAsync(request, limit.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("The API gave no answer in time", error);
        }
    }

    private static T Answer<T>(HttpResponseMessage response, byte[] content, int? retryAfter)
        where T : class
    {
        var status = (int)response.StatusCode;
        // A server in between can answer with a page or with JSON of its own.
        var answer = Parse(content);
        if (response.IsSuccessStatusCode && answer.TryGetProperty("data", out _) && Read<T>(answer) is { } result)
        {
            return result;
        }
        T2? Field<T2>(string name)
            where T2 : class => answer.TryGetProperty(name, out var value) ? Read<T2>(value) : null;
        throw new ApiException(Field<string>("message") ?? $"The API answered with HTTP status {status}", status)
        {
            Code = Field<string>("code"),
            Errors = Field<IList<ApiFieldError>>("errors"),
            RequestId = Field<string>("requestId")
                ?? (response.Headers.TryGetValues("x-request-id", out var ids) ? ids.First() : null),
            RetryAfter = retryAfter,
            SubmissionId = Field<string>("submissionId"),
            Problems = Field<IList<PeppolPdfProblem>>("problems"),
        };
    }

    /// <summary>The JSON object in the content, which is empty when there is none.</summary>
    private static JsonElement Parse(byte[] content)
    {
        try
        {
            var answer = JsonElement.Parse(content);
            return answer.ValueKind == JsonValueKind.Object ? answer : Empty;
        }
        catch (JsonException)
        {
            return Empty;
        }
    }

    /// <summary>The JSON as this type, or nothing when it is something else.</summary>
    private static T? Read<T>(JsonElement json)
        where T : class
    {
        try
        {
            return (T?)json.Deserialize(Json.GetTypeInfo(typeof(T)));
        }
        catch (JsonException)
        {
            return null;
        }
    }

    // An invoice may be sent, so an answer without a field is still an answer.
    private static void AllowMissing(JsonTypeInfo type)
    {
        foreach (var property in type.Properties)
        {
            property.IsRequired = false;
        }
    }

    // The rule of the API for an API key and an idempotency key.
    private static bool IsHeader([NotNullWhen(true)] string? value) =>
        !string.IsNullOrEmpty(value) && value.All(letter => letter is > ' ' and <= '~');

    private static string Text(object value) => value switch
    {
        true => "true",
        false => "false",
        _ => Convert.ToString(value, CultureInfo.InvariantCulture)!,
    };
}

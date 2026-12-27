using System.Diagnostics;

namespace EasyPeppol;

/// <summary>The API with one API key. Use it on a server only.</summary>
public partial class EasyPeppolClient
{
    private static readonly TimeSpan FirstPause = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan LongestPause = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan LongestCheck = TimeSpan.FromSeconds(30);

    private readonly Http _http;

    /// <param name="apiKey">Starts with <c>fs_test_</c> or <c>fs_live_</c>, which decides between Test and Live.</param>
    /// <param name="options">What the client does in another way than by default.</param>
    public EasyPeppolClient(string? apiKey, EasyPeppolOptions? options = null)
        : this(new Http(UserAgent, apiKey, options ?? new()))
    {
    }

    private EasyPeppolClient(Http http) => _http = http;

    /// <summary>Send one invoice or credit note and wait until it is sent</summary>
    /// <remarks>
    /// <para><b>It does not wait until the recipient has the invoice.</b> That can take a while: often less than a minute, but sometimes several minutes. Use a <see href="https://www.budgetinvoice.com/developers/webhooks">webhook</see> or <c>GetStatusAsync</c> to hear whether it was delivered.</para>
    /// <para>It sends the invoice as <c>SendInvoiceAsync</c> does, from its <c>details</c> or from your own UBL in <c>xml</c>, and then requests the status every few seconds, so the API key needs the permission for both.</para>
    /// <list type="bullet">
    /// <item><description><c>sent</c>: the network accepted the invoice and is delivering it, which can still fail.</description></item>
    /// <item><description><c>failed</c>: the invoice was refused. This throws no error, so check the status. <c>ErrorMessage</c> says what went wrong.</description></item>
    /// <item><description><c>unconfirmed</c>: the network gave no answer. The invoice may have been sent, so ask the recipient before you send it again.</description></item>
    /// <item><description><c>sending</c>: the time was up before it was known. The API goes on with the invoice, so do not send it again with another key. Call this again with the same <c>IdempotencyKey</c> to wait longer.</description></item>
    /// <item><description><c>delivered</c>: the recipient already has it, for example when you repeat a call.</description></item>
    /// <item><description>An error with a <c>SubmissionId</c> means that the API already has the invoice, so do not send it again with another key. You get one when the API key does not have the permission to request the status.</description></item>
    /// </list>
    /// </remarks>
    public virtual async Task<SendAndWaitResponse> SendAndWaitAsync(SendAndWaitParams parameters, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        var timeout = parameters.Timeout;
        // Mistakes have to show before the invoice is sent.
        if (string.IsNullOrEmpty(parameters.IdempotencyKey))
        {
            throw new ArgumentException("IdempotencyKey is missing");
        }
        if (timeout == Timeout.InfiniteTimeSpan)
        {
            throw new ArgumentException("Timeout has no end");
        }

        var invoice = new SendInvoiceParams { Body = parameters.Body, IdempotencyKey = parameters.IdempotencyKey };
        var sent = (await SendInvoiceAsync(invoice, cancellationToken).ConfigureAwait(false)).Data;
        var data = new SendAndWaitResponseData
        {
            SubmissionId = sent.SubmissionId,
            Status = sent.Status,
            ErrorMessage = sent.ErrorMessage,
        };
        var clock = Stopwatch.StartNew();
        var pause = FirstPause;
        while (data.Status == "sending" && clock.Elapsed + pause < timeout)
        {
            await Task.Delay(pause, cancellationToken).ConfigureAwait(false);
            pause = Shortest(pause + FirstPause, LongestPause);
            // The loop repeats, so that the time limit counts for that too.
            var check = new EasyPeppolClient(_http.Once(Shortest(timeout - clock.Elapsed, LongestCheck)));
            try
            {
                var answer = await check.GetStatusAsync(new() { SubmissionId = data.SubmissionId }, cancellationToken).ConfigureAwait(false);
                if (answer.Data is { } now)
                {
                    data.Status = now.Sent == true ? "sent" : now.Status ?? data.Status;
                    data.ErrorMessage = now.ErrorMessage;
                }
            }
            catch (ApiException error)
            {
                if (error.Status < 500 && error.Status != 429)
                {
                    error.SubmissionId = data.SubmissionId;
                    throw;
                }
                var wait = TimeSpan.FromSeconds(error.RetryAfter ?? 0);
                pause = wait > pause ? wait : pause;
            }
            catch (Exception error) when (error is HttpRequestException or TimeoutException)
            {
                // Anything else can be over at the next check.
            }
        }
        return new() { Data = data };
    }

    private static TimeSpan Shortest(TimeSpan one, TimeSpan other) => one < other ? one : other;
}

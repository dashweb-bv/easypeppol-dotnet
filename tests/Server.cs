using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace EasyPeppol.Tests;

/// <summary>What the server got: the first line, the headers with small letters and the content.</summary>
internal sealed record Received(string Line, Dictionary<string, string> Headers, string Body);

/// <summary>What the server answers with.</summary>
internal sealed record Answer(object Body, int Status = 200, string Headers = "");

/// <summary>
/// A server on this computer. It gives its answers one by one, and closes the
/// connection when there is none left.
/// </summary>
internal sealed class Server : IDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly Queue<Answer> _answers = [];

    public Server()
    {
        _listener.Start();
        _ = AcceptAsync();
    }

    public Uri Url => new($"http://{_listener.LocalEndpoint}");

    public List<Received> Requests { get; } = [];

    public void AnswerWith(params Answer[] answers)
    {
        Requests.Clear();
        _answers.Clear();
        Array.ForEach(answers, _answers.Enqueue);
    }

    public void Dispose() => _listener.Dispose();

    private async Task AcceptAsync()
    {
        while (true)
        {
            var client = await _listener.AcceptTcpClientAsync();
            _ = ServeAsync(client);
        }
    }

    private async Task ServeAsync(TcpClient client)
    {
        using var _ = client;
        // Every letter is one byte in this, as in the length of the content.
        using var reader = new StreamReader(client.GetStream(), Encoding.Latin1);
        while (await reader.ReadLineAsync() is { } line)
        {
            var headers = new Dictionary<string, string>();
            while (await reader.ReadLineAsync() is { Length: > 0 } header)
            {
                var parts = header.Split(": ", 2);
                headers[parts[0].ToLowerInvariant()] = parts[1];
            }
            var body = new char[int.Parse(headers.GetValueOrDefault("content-length", "0"))];
            // Reading nothing would wait for the next request.
            if (body.Length > 0)
            {
                await reader.ReadBlockAsync(body);
            }
            Requests.Add(new(line, headers, Encoding.UTF8.GetString(Encoding.Latin1.GetBytes(body))));
            if (!_answers.TryDequeue(out var answer))
            {
                return;
            }
            var content = JsonSerializer.SerializeToUtf8Bytes(answer.Body);
            var start = $"HTTP/1.1 {answer.Status} Status\r\nContent-Length: {content.Length}\r\n{answer.Headers}\r\n";
            await client.GetStream().WriteAsync((byte[])[.. Encoding.Latin1.GetBytes(start), .. content]);
        }
    }
}

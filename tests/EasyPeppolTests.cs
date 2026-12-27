using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EasyPeppol.Tests;

[TestClass]
public sealed class EasyPeppolTests : IDisposable
{
    private const string Id = "bd9f47f3-7bc4-4760-a1dc-8c33df6496f3";

    private readonly Server _api = new();
    private readonly EasyPeppolClient _peppol;

    public EasyPeppolTests() => _peppol = new("fs_test_key", new() { BaseUrl = _api.Url });

    private static PeppolInvoiceRequest Invoice => new() { Xml = "PEludm9pY2UvPg==" };

    private static SendInvoiceParams Sending => new() { IdempotencyKey = "invoice-1", Body = Invoice };

    private static SendAndWaitParams Waiting => new() { IdempotencyKey = "invoice-1", Body = Invoice };

    private static Answer Submission(string status, JsonObject? fields = null)
    {
        var data = fields ?? [];
        data["submissionId"] = Id;
        data["status"] = status;
        return new(new JsonObject { ["data"] = data });
    }

    public void Dispose() => _api.Dispose();

    [TestMethod]
    public async Task SendsAnInvoiceAndRequestsItsStatus()
    {
        _api.AnswerWith(Submission("sending", new() { ["success"] = true }), Submission("delivered"));
        var sent = (await _peppol.SendInvoiceAsync(Sending)).Data;
        Assert.AreEqual(Id, sent.SubmissionId);
        Assert.AreEqual("sending", sent.Status);
        Assert.IsTrue(sent.Success);
        var status = (await _peppol.GetStatusAsync(new() { SubmissionId = sent.SubmissionId })).Data;
        Assert.AreEqual("delivered", status.Status);

        var (line, headers, body) = _api.Requests[0];
        Assert.AreEqual("POST /v1/peppol/invoice HTTP/1.1", line);
        Assert.AreEqual("Bearer fs_test_key", headers["authorization"]);
        Assert.AreEqual("invoice-1", headers["idempotency-key"]);
        Assert.AreEqual("application/json", headers["content-type"]);
        Assert.MatchesRegex(@"^easypeppol-dotnet/\d+\.\d+\.\d+$", headers["user-agent"]);
        Assert.AreEqual("""{"xml":"PEludm9pY2UvPg=="}""", body);
        Assert.AreEqual($"GET /v1/peppol/invoice/{Id} HTTP/1.1", _api.Requests[1].Line);
    }

    [TestMethod]
    public async Task SendsTheInvoiceThatItReadBackAsItCame()
    {
        // A field that this version does not know must not get lost.
        var invoice = JsonNode.Parse("""
            {
              "type": "invoice", "number": "ABCD.0001", "issueDate": "2027-01-15", "dueDate": "",
              "currency": "EUR", "reference": "", "creditedInvoice": "",
              "supplier": { "name": "é€", "newField": [1, null] },
              "customer": { "name": "Klant A" },
              "pricesIncludeVat": false,
              "lines": [{ "description": "Advice", "quantity": 0.1, "unit": "", "unitPrice": 1234567.89, "discountPercent": null, "vatRate": 21, "amount": null }],
              "discountPercent": null, "discountAmount": null, "vat": [], "totalExclVat": 95.00,
              "totalVat": null, "totalInclVat": null, "paid": null, "amountDue": null,
              "zeroVatReason": "none", "zeroVatText": "", "payment": "transfer", "iban": "",
              "paymentReference": "", "newField": { "a_b": null }
            }
            """)!;
        _api.AnswerWith(
            Submission("awaiting_approval", new() { ["review"] = new JsonObject { ["invoice"] = invoice.DeepClone() } }),
            Submission("sending"));
        var read = (await _peppol.GetStatusAsync(new() { SubmissionId = Id })).Data.Review!.Invoice;
        Assert.AreEqual(0.1m, read.Lines[0].Quantity);
        await _peppol.ApprovePdfAsync(new() { SubmissionId = Id, Body = new() { Invoice = read } });
        var sent = JsonNode.Parse(_api.Requests[1].Body)!["invoice"];
        Assert.IsTrue(JsonNode.DeepEquals(invoice, sent), $"{sent}");
    }

    [TestMethod]
    public async Task ApprovesAnInvoiceWithoutChanges()
    {
        _api.AnswerWith(Submission("sending"), Submission("sending"));
        await _peppol.ApprovePdfAsync(new() { SubmissionId = Id, Body = new() });
        await _peppol.ApprovePdfAsync(new() { SubmissionId = Id });
        Assert.AreEqual("{}", _api.Requests[0].Body);
        Assert.AreEqual("0", _api.Requests[1].Headers["content-length"]);
        Assert.IsFalse(_api.Requests[1].Headers.ContainsKey("content-type"));
    }

    [TestMethod]
    public async Task GivesAnErrorOfTheApiAsAnApiException()
    {
        _api.AnswerWith(new Answer(new
        {
            code = "duplicate_invoice",
            message = "This invoice number was already sent.",
            requestId = Id,
            submissionId = Id,
            problems = new[] { new { code = "total", field = "lines", message = "Wrong", blocking = true } },
        }, 409));
        var error = await Assert.ThrowsExactlyAsync<ApiException>(() => _peppol.SendInvoiceAsync(Sending));
        Assert.AreEqual("This invoice number was already sent.", error.Message);
        Assert.AreEqual(409, error.Status);
        Assert.AreEqual(ApiErrorCode.DuplicateInvoice, error.Code);
        Assert.AreEqual(Id, error.RequestId);
        Assert.AreEqual(Id, error.SubmissionId);
        Assert.IsTrue(error.Problems!.Single().Blocking);
        Assert.IsNull(error.Errors);
        Assert.IsNull(error.RetryAfter);
        Assert.HasCount(1, _api.Requests);
    }

    [TestMethod]
    public async Task RepeatsTheSameRequestAfterALimit()
    {
        _api.AnswerWith(new Answer(new { code = "rate_limit_exceeded" }, 429, "Retry-After: 1\r\n"), Submission("sending"));
        await _peppol.SendInvoiceAsync(Sending);
        var (first, second) = (_api.Requests[0], _api.Requests[1]);
        Assert.AreEqual((first.Line, first.Body), (second.Line, second.Body));
        CollectionAssert.AreEquivalent(first.Headers, second.Headers);
    }

    [TestMethod]
    public async Task NeverRepeatsARequestWithoutAnAnswer()
    {
        // The second request is on the connection of the first, which then closes.
        _api.AnswerWith(Submission("sending"));
        await _peppol.GetStatusAsync(new() { SubmissionId = Id });
        await Assert.ThrowsExactlyAsync<HttpRequestException>(() => _peppol.ApprovePdfAsync(new() { SubmissionId = Id }));
        Assert.HasCount(2, _api.Requests);
    }

    [TestMethod]
    public async Task GivesTheReceivedDocumentsOfAllPages()
    {
        _api.AnswerWith(
            new Answer(new { data = new[] { new { documentId = "1" } }, nextCursor = "a&b" }),
            new Answer(new { data = new[] { new { documentId = "2" } }, nextCursor = (string?)null }));
        var found = new List<string>();
        await foreach (var item in _peppol.ListReceivedDocumentsAllAsync(new() { Fetched = false }))
        {
            found.Add(item.DocumentId);
        }
        CollectionAssert.AreEqual(new[] { "1", "2" }, found);
        CollectionAssert.AreEqual(
            new[]
            {
                "GET /v1/peppol/received-documents?fetched=false&limit=100 HTTP/1.1",
                "GET /v1/peppol/received-documents?fetched=false&limit=100&cursor=a%26b HTTP/1.1",
            },
            _api.Requests.Select(request => request.Line).ToList());
    }

    [TestMethod]
    public async Task SendsAnInvoiceAndWaitsUntilItIsSent()
    {
        _api.AnswerWith(Submission("sending"), Submission("sending", new() { ["sent"] = true }));
        var answer = await _peppol.SendAndWaitAsync(Waiting);
        Assert.AreEqual((Id, "sent", null), (answer.Data.SubmissionId, answer.Data.Status, answer.Data.ErrorMessage));
    }

    [TestMethod]
    public async Task StopsWhenTheTimeIsUp()
    {
        _api.AnswerWith(Submission("sending"));
        var clock = Stopwatch.StartNew();
        var invoice = Waiting;
        // The first check is after 1 second and the next after 3, so this gives one
        // check, with time for a busy computer to make it.
        invoice.Timeout = TimeSpan.FromSeconds(2.9);
        var answer = await _peppol.SendAndWaitAsync(invoice);
        Assert.AreEqual("sending", answer.Data.Status);
        Assert.IsLessThan(7, clock.Elapsed.TotalSeconds);
        Assert.HasCount(2, _api.Requests);
    }

    [TestMethod]
    public async Task StopsWhenTheCallerCancels()
    {
        // The check is after a second and asks for a wait of 30, in which the caller
        // cancels.
        _api.AnswerWith(Submission("sending"), new Answer(new { code = "rate_limit_exceeded" }, 429, "Retry-After: 30\r\n"));
        var clock = Stopwatch.StartNew();
        using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(4));
        await Assert.ThrowsAsync<OperationCanceledException>(() => _peppol.SendAndWaitAsync(Waiting, cancellation.Token));
        Assert.IsLessThan(10, clock.Elapsed.TotalSeconds);
        Assert.HasCount(2, _api.Requests);
    }

    [TestMethod]
    public async Task UsesTheGivenHttpClient()
    {
        var log = new Log();
        var peppol = new EasyPeppolClient("fs_test_key", new() { BaseUrl = _api.Url, HttpClient = new(log) });
        _api.AnswerWith(Submission("sending"), Submission("delivered"));
        await peppol.SendAndWaitAsync(Waiting);
        CollectionAssert.AreEqual(new[] { 200, 200 }, log.Statuses);
    }

    [TestMethod]
    public async Task GivesATimeoutOfTheGivenHttpClient()
    {
        var client = new HttpClient(new Silent()) { Timeout = TimeSpan.FromSeconds(0.1) };
        var peppol = new EasyPeppolClient("fs_test_key", new() { HttpClient = client });
        await Assert.ThrowsExactlyAsync<TimeoutException>(() => peppol.ListTestInvoicesAsync());
    }

    [TestMethod]
    public async Task GivesAnotherErrorWithoutAnAnswer()
    {
        // Nothing listens on this port.
        var peppol = new EasyPeppolClient("fs_test_key", new() { BaseUrl = new("http://127.0.0.1:1") });
        await Assert.ThrowsExactlyAsync<HttpRequestException>(() => peppol.SendInvoiceAsync(Sending));
    }

    [TestMethod]
    public async Task ShowsAnAnswerAsJson()
    {
        const string Json = """{"data":[{"number":"ABCD.0001","status":"paid","newField":"é+"}]}""";
        _api.AnswerWith(new Answer(JsonNode.Parse(Json)!));
        Assert.AreEqual(Json, $"{await _peppol.ListTestInvoicesAsync()}");
    }

    [TestMethod]
    public void KeepsTheKeyOutOfALog() =>
        Assert.DoesNotContain("fs_test", $"{_peppol} {JsonSerializer.Serialize(_peppol)}");

    [TestMethod]
    [DataRow("", 1000)]
    [DataRow("a\r\nX-Other: b", 1000)]
    [DataRow("invoice-1", Timeout.Infinite)]
    public async Task SendsNothingAfterAMistake(string idempotencyKey, int milliseconds)
    {
        _api.AnswerWith();
        await Assert.ThrowsExactlyAsync<ArgumentException>(() => _peppol.SendAndWaitAsync(new()
        {
            IdempotencyKey = idempotencyKey,
            Body = Invoice,
            Timeout = TimeSpan.FromMilliseconds(milliseconds),
        }));
        Assert.IsEmpty(_api.Requests);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("fs_test\nkey")]
    public void NeedsAnApiKey(string? key)
    {
        var error = Assert.ThrowsExactly<ArgumentException>(() => new EasyPeppolClient(key));
        Assert.AreEqual("apiKey is missing or not valid", error.Message);
    }

    [TestMethod]
    public async Task CanBeReplacedInTheTestsOfACaller()
    {
        EasyPeppolClient peppol = new Fake();
        Assert.IsEmpty((await peppol.ListTestInvoicesAsync()).Data);
    }

    private sealed class Log() : DelegatingHandler(new SocketsHttpHandler())
    {
        public List<int> Statuses { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);
            Statuses.Add((int)response.StatusCode);
            return response;
        }
    }

    private sealed class Silent : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            throw new UnreachableException();
        }
    }

    private sealed class Fake() : EasyPeppolClient("fs_test_key")
    {
        public override Task<SampleInvoicesResponse> ListTestInvoicesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new SampleInvoicesResponse { Data = [] });
    }
}

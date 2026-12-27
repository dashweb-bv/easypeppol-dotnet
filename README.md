# easypeppol

[![NuGet version](https://img.shields.io/nuget/v/EasyPeppol.svg)](https://www.nuget.org/packages/EasyPeppol)
[![License](https://img.shields.io/github/license/dashweb-bv/easypeppol-dotnet.svg)](https://opensource.org/license/mit)

Send invoices and credit notes through Peppol from .NET with one call: give the details, such as the customer and the lines, or your own UBL.

- **No access point of your own.** The [Factuur Simpel Peppol API](https://www.budgetinvoice.com/features/peppol-api) checks your invoice, sends it over the Peppol network and follows its status.
- **Free to test.** With a Test key the invoice arrives in your own account and never at your customer.
- **No need to keep asking.** A [webhook](#webhooks) tells your server when an invoice is delivered, or why not.
- **With or without UBL.** Give the [details](#with-details), and the API makes the UBL and a PDF for your customer. Or send [your own UBL](#with-your-own-ubl). Do you only have a PDF? The API [reads the invoice from it](#only-a-pdf), and sends it after your approval.
- **Receive too.** Your software can [get the invoices](#receive-invoices) that your suppliers send you through Peppol.
- **Nothing is sent twice.** Give each invoice a key of its own, and you can safely repeat a request.
- **C# types** for every request, answer and error, and no other dependencies.

## Pricing

This package, testing with a Test key and your Peppol registration are free. With a Live key you pay for each invoice that you send. You need no plan, and there is no monthly fee and no minimum volume.

| Invoices per year | Price per invoice |
| ----------------- | ----------------- |
| 1 to 3,000        | €0.35             |
| 3,001 to 10,000   | €0.25             |
| 10,001 to 50,000  | €0.18             |
| 50,001 to 250,000 | €0.15             |
| From 250,001      | €0.12             |

All prices exclude VAT and can change, so [check the current prices](https://www.budgetinvoice.com/features/peppol-api#api-pricing-heading). Each price is only for the invoices in its own row: for 5,000 invoices in a year you pay 3,000 × €0.35 + 2,000 × €0.25 = €1,550. We count from the moment you create your account, and start again at 0 each year.

- **Only a PDF** costs €0.02 extra per invoice, because the API makes the e-invoice from it. An invoice as `details` costs the same as your own UBL, and a PDF or attachments with it cost nothing extra.
- **Receiving** invoices and viewing them in your account is free. One that your software [gets](#receive-invoices), or that is forwarded by email, costs the same as an invoice that you send and counts in the same table. You pay for it once.
- **What counts:** an invoice that the network accepted, also when the delivery fails after that. When you then send it again, it counts again.
- **What does not count:** an invoice that failed before that, a PDF that was not sent, and a repeated request with the same `IdempotencyKey`.

## Before you start

1. [Create an account](https://www.budgetinvoice.com/developers/getting-started) and a Test key in the Peppol & PDF API console.
2. Store the key as the environment variable `API_KEY` on your server. Never use this package in a browser or app: others can read your key there.
3. Turn on Peppol in the settings of your account. You can already do the first request below without it.

## Install

```sh
dotnet add package EasyPeppol
```

You need .NET 10 or later.

## First request

Check that your Test key works:

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

var answer = await peppol.ListTestInvoicesAsync();
foreach (var invoice in answer.Data)
{
    Console.WriteLine($"{invoice.Number} {invoice.Status}");
}
```

The text on this page has the names of the fields as the API has them. In C# they start with a capital: `companyNumber` is `CompanyNumber`.

Do you use ASP.NET Core? Then one client is enough for your whole app: `builder.Services.AddSingleton(new EasyPeppolClient(builder.Configuration["API_KEY"]));`.

## Send an invoice

`SendInvoiceAsync` takes the invoice in one of two ways, and does the rest for you:

| What you have                                                  | What you send               | What the API does                                              |
| -------------------------------------------------------------- | --------------------------- | -------------------------------------------------------------- |
| The details of the invoice, such as the customer and the lines | [`details`](#with-details)  | Calculates the totals and the VAT, and makes the UBL and a PDF |
| A UBL file from your own software                              | [`xml`](#with-your-own-ubl) | Checks your UBL and sends it                                   |

Send one of the two, not both. The price, the answer, the [status](#statuses) and the [webhooks](#webhooks) are the same, and `SendAndWaitAsync` takes both too. Do you have neither? Then [send only the PDF](#only-a-pdf).

### With details

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

var answer = await peppol.SendInvoiceAsync(new()
{
    // Your own value for this invoice. Use it again when no answer comes.
    IdempotencyKey = "invoice-2027-0001",
    Body = new PeppolInvoiceDetailsRequest
    {
        Details = new()
        {
            Number = "2027-0001",
            IssueDate = new DateOnly(2027, 1, 15),
            DueDate = new DateOnly(2027, 1, 29),
            Customer = new()
            {
                Name = "Klant A",
                Street = "Klantweg 10",
                Zip = "3511 AA",
                City = "Utrecht",
                Country = "NL",
                CompanyNumber = "87654321",
            },
            Lines =
            [
                new() { Description = "Advice", Quantity = 2, UnitPrice = 95, VatRate = 21 },
                new() { Description = "Handbook", UnitPrice = 25, VatRate = 9 },
            ],
            Iban = "NL91ABNA0417164300",
        },
    },
});
Console.WriteLine($"{answer.Data.SubmissionId} {answer.Data.Status}");
```

- The sender is your company, with the name, address and numbers from your settings in Factuur Simpel.
- The invoice goes to the Peppol ID that the `companyNumber` or `vatNumber` of the customer stands for. Does your customer have another one? Then give it in `peppolId`.
- Amounts are in euros and without VAT. Do your prices include VAT? Then set `pricesIncludeVat`.
- For lines without VAT, set `vatRate` to 0 and say why in `zeroVatReason`, such as `reverse_charge`.
- Is something wrong or missing? Then you get an [error](#errors) that names the fields, such as `details.lines[0].vatRate`, and nothing is sent.

[The reference](https://www.budgetinvoice.com/developers/reference/peppol-api) has all fields, such as discounts, a direct debit and a note.

### With your own UBL

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

await peppol.SendInvoiceAsync(new()
{
    IdempotencyKey = "invoice-2026-0001",
    Body = new PeppolInvoiceRequest
    {
        Xml = Convert.ToBase64String(File.ReadAllBytes("invoice.xml")),
    },
});
```

`xml` is one UBL invoice in base64, with the Peppol address of the recipient in it. Do you have the XML as a text? Then use `Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(xml))`.

### Credit notes

With `details`, set `type` to `credit_note` and give the number of the invoice that it is about in `creditedInvoice`. Give all amounts as positive amounts:

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

await peppol.SendInvoiceAsync(new()
{
    IdempotencyKey = "credit-2027-0002",
    Body = new PeppolInvoiceDetailsRequest
    {
        Details = new()
        {
            Type = "credit_note",
            Number = "2027-0002",
            CreditedInvoice = "2027-0001",
            IssueDate = new DateOnly(2027, 1, 20),
            Customer = new()
            {
                Name = "Klant A",
                Street = "Klantweg 10",
                Zip = "3511 AA",
                City = "Utrecht",
                Country = "NL",
                CompanyNumber = "87654321",
            },
            Lines = [new() { Description = "Handbook", UnitPrice = 25, VatRate = 9 }],
        },
    },
});
```

With your own UBL, send an `Invoice` with negative amounts. The API does not take a UBL `CreditNote`.

### A PDF and attachments

Add them next to `details` or `xml`:

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

await peppol.SendInvoiceAsync(new()
{
    IdempotencyKey = "invoice-2026-0002",
    Body = new PeppolInvoiceRequest
    {
        Xml = Convert.ToBase64String(File.ReadAllBytes("invoice.xml")),
        Pdf = Convert.ToBase64String(File.ReadAllBytes("invoice.pdf")),
        Attachments =
        [
            new()
            {
                Filename = "work-order.pdf",
                Content = Convert.ToBase64String(File.ReadAllBytes("work-order.pdf")),
            },
        ],
    },
});
```

The API puts the files in the UBL invoice for you. With `details` and without `pdf`, it makes a PDF itself, in a plain design. Do you want your own design? The [PDF API](https://www.budgetinvoice.com/developers/reference/pdf-api) creates the PDF from your data. One API key can have the permissions for both APIs.

### Only a PDF

Do you have nothing but the PDF of the invoice? Then send that:

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

var answer = await peppol.SendPdfAsync(new()
{
    IdempotencyKey = "invoice-2026-0003",
    Body = new() { Pdf = Convert.ToBase64String(File.ReadAllBytes("invoice.pdf")) },
});
Console.WriteLine($"{answer.Data.SubmissionId} {answer.Data.Status}");
```

The API reads the invoice from the PDF, and can make mistakes. So it sends nothing yet: the status becomes `awaiting_approval`, or `failed` when the PDF cannot be used. The [webhook message](#webhooks) and `GetStatusAsync` then have a `review`, with the `invoice` that it read and the `problems` that it found. Compare the invoice with the PDF before you approve it:

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

await peppol.ApprovePdfAsync(new()
{
    // The SubmissionId that SendPdfAsync gave you.
    SubmissionId = "4d1c2f0a-8b7e-4c55-9f43-2a6be1d07c38",
});
```

Is something wrong? Then correct `review.invoice` and send it along, whole, as `Body = new() { Invoice = invoice }`. Only the sender, `supplier`, cannot be changed. You have 7 days to approve an invoice.

With `SendImmediately = true` next to `pdf`, an invoice goes out without your approval when the API finds nothing wrong. Otherwise it still waits for you.

## Webhooks

The invoice is sent in the background. With a webhook, your server gets a message as soon as the status changes, so you do not have to keep asking.

1. Open Webhooks in the [Peppol & PDF API console](https://app.budgetinvoice.com/api-console).
2. Fill in the address of your server for Test, for Live or for both. It has to start with `https://`.
3. Copy the signing secret there, and set it as the environment variable `WEBHOOK_SECRET` on your server. Test and Live each have their own.

Anyone who knows the address can send something to it, so check the signature of every message. That takes one more package:

```sh
dotnet add package StandardWebhooks.StandardWebhooks
```

```csharp
using System.Text.Json.Nodes;
using StandardWebhooks;
using StandardWebhooks.Exceptions;

var webhook = new Webhook(Environment.GetEnvironmentVariable("WEBHOOK_SECRET")!);
var app = WebApplication.Create(args);

app.MapPost("/", async (HttpRequest request) =>
{
    // The signature is for the body as it came in, so do not parse it first.
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();
    try
    {
        webhook.Verify(body, name => request.Headers[name!]);
    }
    catch (WebhookVerificationException)
    {
        return Results.BadRequest();
    }
    var message = JsonNode.Parse(body)!;
    Console.WriteLine($"{message["submissionId"]} {message["status"]} {message["errorMessage"]}");
    return Results.NoContent();
});

app.Run();
```

This is the whole `Program.cs` of an app that `dotnet new web` makes.

A message looks like this. [The reference](https://www.budgetinvoice.com/developers/reference/peppol-api#webhook) has all fields.

```json
{
  "submissionId": "bd9f47f3-7bc4-4760-a1dc-8c33df6496f3",
  "filename": "invoice-bd9f47f3.xml",
  "status": "delivered",
  "targetNetwork": "auto",
  "recipient": { "scheme": "0106", "id": "00844444" },
  "updatedAt": "2027-01-15T09:42:11.202Z"
}
```

- Answer within 10 seconds with a status from 200 to 299, and do heavy work after that. Otherwise the API tries again, seven more times in about a day.
- The same message can come more than once, with the same `webhook-id` in its headers. Process it once.
- Messages can come in a different order. Skip one with an older `updatedAt` than you already have.

With **Send test message** in the console you try your address. That message has `test: true` and is about an invoice that does not exist. [Read more about webhooks](https://www.budgetinvoice.com/developers/webhooks).

## Receive invoices

Your software can also get the invoices and credit notes that you receive through Peppol, each with the UBL file and a PDF. Turn it on under Received in the [Peppol & PDF API console](https://app.budgetinvoice.com/api-console), for Test, for Live or for both. You get what arrives after that.

Get them with an API key that has the permission to receive:

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

// Only what you did not get with GetReceivedDocumentAsync yet.
await foreach (var item in peppol.ListReceivedDocumentsAllAsync(new() { Fetched = false }))
{
    var answer = await peppol.GetReceivedDocumentAsync(new() { DocumentId = item.DocumentId });
    var document = answer.Data;
    Console.WriteLine($"{document.Type} {document.Supplier.Name} {document.Number} {document.Total}");
}
```

- The files are at `files.ubl.url` and `files.pdf.url`. The links need no API key: anyone who has them can download the files, so keep them secret.
- Download the files within 30 days. After that, the links and `GetReceivedDocumentAsync` no longer work.
- With a Live key you pay for a document once, the same as for an invoice that you send. If your balance is too low for it, you get an error with the code `insufficient_balance` and pay nothing. The list and everything with a Test key are free.

Your [webhook](#webhooks) can get them too, as soon as they arrive. Such a message has the `type` `peppol.document.received`, and in `document` the same as `GetReceivedDocumentAsync` gives in `data`. A document that only your webhook got stays new in the list, until you get it with `GetReceivedDocumentAsync`: compare the `documentId` when you use both. A message about a status has no `type`. Let your server handle both before you turn it on. [Read more about received documents](https://www.budgetinvoice.com/developers/webhooks#received-documents).

## Wait until the invoice is sent

`SendInvoiceAsync` answers as soon as the API has the invoice. Do you want to know that it was sent, without a webhook? Then use `SendAndWaitAsync`:

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

var answer = await peppol.SendAndWaitAsync(new()
{
    IdempotencyKey = "invoice-2026-0004",
    Body = new PeppolInvoiceRequest
    {
        Xml = Convert.ToBase64String(File.ReadAllBytes("invoice.xml")),
    },
});
Console.WriteLine($"{answer.Data.SubmissionId} {answer.Data.Status} {answer.Data.ErrorMessage}");
```

**It does not wait until the recipient has the invoice.** That can take a while: often less than a minute, but sometimes several minutes. Use a [webhook](#webhooks) or [request the status](#request-the-status-yourself) to hear whether it was delivered.

Check the `status` that you get:

- `sent`: the network accepted the invoice and is delivering it, which can still fail.
- `failed`: the invoice was refused. You get no error for this. `errorMessage` says why, such as a recipient who is not on Peppol.
- `unconfirmed`: the network gave no answer. The invoice may have been sent, so ask the recipient before you send it again.
- `sending`: the time was up before it was known. The API goes on with the invoice, so do not send it again with another key. Call `SendAndWaitAsync` again with the same `IdempotencyKey` to wait longer.
- `delivered`: the recipient already has it, for example when you repeat a call.

It waits for a minute at most, or for the `TimeSpan` in `Timeout`. The API key needs the permissions to send and to request the status. Without the second one, the API still takes the invoice, and you get an error with its `SubmissionId`. For [only a PDF](#only-a-pdf), use a webhook.

## Request the status yourself

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

var answer = await peppol.GetStatusAsync(new()
{
    // The SubmissionId that SendInvoiceAsync gave you.
    SubmissionId = "bd9f47f3-7bc4-4760-a1dc-8c33df6496f3",
});
Console.WriteLine(answer.Data.Status);
```

While the status is `sending`, `answer.Data.Sent` says whether the invoice went out.

## Statuses

| Status              | Meaning                                                                                        |
| ------------------- | ---------------------------------------------------------------------------------------------- |
| `reading`           | Only for a PDF without UBL: the API reads the invoice. You get no webhook message for this.    |
| `awaiting_approval` | Only for a PDF without UBL: the invoice waits for your approval.                               |
| `sending`           | The invoice is on its way. That often takes less than a minute, but sometimes several minutes. |
| `delivered`         | The invoice was delivered.                                                                     |
| `failed`            | The invoice was not delivered. `errorMessage` says why. Send it again with a new key.          |
| `unconfirmed`       | The network did not confirm the delivery. Ask the recipient before you send the invoice again. |

## Errors

An error from the API is an `ApiException`:

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"));

try
{
    await peppol.SendInvoiceAsync(new()
    {
        IdempotencyKey = "invoice-2026-0005",
        Body = new PeppolInvoiceRequest
        {
            Xml = Convert.ToBase64String(File.ReadAllBytes("invoice.xml")),
        },
    });
}
catch (ApiException error)
{
    // Without an answer from the API it is an HttpRequestException or a TimeoutException.
    Console.WriteLine($"{error.Status} {error.Code} {error.Message} {error.RequestId}");
}
```

- `Status` and `Code` are for your code. [All codes](https://www.budgetinvoice.com/developers/errors) are in the documentation. The API can add codes, so go by `Status` for a code that you do not know.
- `Errors` has the field and the message of each error in your input, such as `details.customer.companyNumber`.
- `RequestId` lets support find the request. Keep it in your log. Only an error that does not reach the API has none.
- `SubmissionId` is the submission that the API already has: the earlier one when the `Code` is `duplicate_invoice`, if you sent that one with the API, or the new one after `SendAndWaitAsync`.
- `Problems` is what is wrong in the invoice when the `Code` is `invoice_has_problems`, after `ApprovePdfAsync`.

Any other error means that no answer came, or that the call has a mistake, such as an `IdempotencyKey` with a space in it. After a mistake, nothing was sent.

### Repeat a request

When a request goes over a [limit](https://www.budgetinvoice.com/developers/limits), the package waits for as long as the API asks and repeats it, at most two times. When the API asks for more than a minute, you get the error at once, with the number of seconds in `RetryAfter`.

It repeats nothing else, because the invoice may already have been accepted. When no answer comes within five minutes, or one with status 500 or 503, repeat the request yourself with the same `IdempotencyKey`. The invoice is then not sent twice: you get the first submission back, with the status that it has by then. Check that status, because it can already be `failed`.

`ApprovePdfAsync` has no key. When no answer comes, request the status first: with `awaiting_approval` you can approve the invoice again.

## Go live

Activate the Peppol API in the [Peppol & PDF API console](https://app.budgetinvoice.com/api-console) and top up your balance. Then replace the Test key, which starts with `fs_test_`, by a Live key, which starts with `fs_live_`. Do you use a webhook? Then set the Live signing secret with it. Your code stays the same, but `ListTestInvoicesAsync` only works with a Test key. With a Live key the invoice really goes to your customer and its [price](https://www.budgetinvoice.com/features/peppol-api) comes off your balance. When the balance is too low, the API sends nothing and the `Code` is `insufficient_balance`: top up and repeat the request with the same `IdempotencyKey`.

## Options

```csharp
using EasyPeppol;

var peppol = new EasyPeppolClient(Environment.GetEnvironmentVariable("API_KEY"), new()
{
    // How often a request over a limit is repeated. 0 turns it off.
    MaxRetries = 5,
    // Your own HttpClient, such as one with a proxy. This one gives up sooner
    // when it cannot connect.
    HttpClient = new(new SocketsHttpHandler
    {
        ConnectTimeout = TimeSpan.FromSeconds(10),
        // An invoice must not go to another address.
        AllowAutoRedirect = false,
    }),
});

await peppol.ListTestInvoicesAsync();
```

An `HttpClient` waits 100 seconds for an answer, unless you set its `Timeout`. Do not let its handler repeat a request by itself. Every method also takes a `CancellationToken`.

`BaseUrl` is for another address of the API than `https://api.budgetinvoice.com`.

## Versions

This package follows [semantic versioning](https://semver.org). A new major version is a change that can ask something of your code. A minor version can add to the types what the API has added, such as a status. An older version keeps working for as long as the [version of the API](https://www.budgetinvoice.com/developers/versions) that it calls.

## Support

Read the [API reference](https://www.budgetinvoice.com/developers/reference/peppol-api). Does the package not do what it should? [Open an issue](https://github.com/dashweb-bv/easypeppol-dotnet/issues), without an API key or an invoice in it. For your account and your invoices, [ask us](https://www.budgetinvoice.com/support).

This package is made by Dashweb B.V., the company behind Factuur Simpel, and not by OpenPeppol.

[MIT license](https://opensource.org/license/mit)

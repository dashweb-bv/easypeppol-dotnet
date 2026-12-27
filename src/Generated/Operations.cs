// Generated; do not edit.

using System.Runtime.CompilerServices;

namespace EasyPeppol;

public partial class EasyPeppolClient
{
    private const string UserAgent = "easypeppol-dotnet/1.6.0";

    /// <summary>Submit one invoice or credit note to Peppol</summary>
    /// <remarks>
    /// <para>Checks a single invoice, saves it as a submission and queues it for sending. Send the invoice as <c>details</c>, such as the customer and the lines, and we make the UBL and the PDF. Or send your own UBL in <c>xml</c>. A request holds one of the two.</para>
    /// <para><b>Authentication</b></para>
    /// <list type="bullet">
    /// <item><description>Send an API key with the permission to send e-invoices through Peppol as a bearer token: <c>Authorization: Bearer &lt;API key&gt;</c>. A Test key starts with <c>fs_test_</c> and a Live key with <c>fs_live_</c>.</description></item>
    /// <item><description>Create the key in Factuur Simpel, under API keys, and follow the <see href="https://www.budgetinvoice.com/developers">documentation</see> for a complete example.</description></item>
    /// </list>
    /// <para><b>An invoice as details</b></para>
    /// <list type="bullet">
    /// <item><description>Give the number, the dates, the customer and the lines in <c>details</c>. We calculate the totals and the VAT by the rules of Peppol, once per VAT rate. Amounts are in euros.</description></item>
    /// <item><description>The sender is the company of the API key, with the name, address, VAT number and registration number from the settings of the app. The IBAN comes from the request.</description></item>
    /// <item><description>The invoice goes to <c>customer.peppolId</c>. Without it, we use the Peppol ID that the registration number or VAT number of the customer stands for.</description></item>
    /// <item><description>For a credit note, set <c>type</c> to <c>credit_note</c>, give the number of the original invoice in <c>creditedInvoice</c>, and give all amounts as positive amounts.</description></item>
    /// <item><description>For lines without VAT, set <c>vatRate</c> to 0 and say why in <c>zeroVatReason</c>. One invoice can have one such reason.</description></item>
    /// <item><description>We add a PDF of the invoice for the recipient, in Dutch or English. To use your own, send it in <c>pdf</c>.</description></item>
    /// <item><description>Wrong or missing details give <c>validation_failed</c>, and <c>errors</c> says which fields, such as <c>details.lines[0].vatRate</c>. Nothing is sent then.</description></item>
    /// <item><description>Details go through Peppol, so there is no <c>targetNetwork</c>. For KSeF, or for something that <c>details</c> does not have, send UBL.</description></item>
    /// </list>
    /// <para><b>An invoice as UBL</b></para>
    /// <list type="bullet">
    /// <item><description><c>xml</c> must be a base64-encoded XML document.</description></item>
    /// <item><description>ZIP files are rejected for this endpoint.</description></item>
    /// <item><description>XML must be a valid UBL invoice and include a recipient Peppol identifier.</description></item>
    /// </list>
    /// <para><b>PDF and other files</b></para>
    /// <list type="bullet">
    /// <item><description>With UBL, send the PDF of the invoice in <c>pdf</c>, and supporting documents such as a work order in <c>attachments</c>, each in base64. You can also leave them out, or put them in the XML yourself.</description></item>
    /// <item><description>We add them to the UBL invoice as <c>cac:AdditionalDocumentReference</c>, as Peppol BIS Billing 3.0 carries them: the invoice PDF before the files that the XML already has, named after the invoice number, and the attachments after them. The XML is otherwise sent as you sent it. Many receivers show the first PDF as the invoice, so send the invoice PDF in <c>pdf</c> or in the XML.</description></item>
    /// <item><description>Attachments may be PDF, PNG, JPEG, CSV, XLSX or ODS files, the file types of Peppol BIS Billing 3.0; a spreadsheet with macros is refused. The invoice can hold at most 10 files, <c>pdf</c> and the files that the XML already has included. The files in <c>pdf</c> and <c>attachments</c> may be 10 MB together before base64. Every file must be new to the invoice and have its own name: leave out <c>pdf</c> when the XML already has the invoice PDF.</description></item>
    /// <item><description>Files reach the recipient over Peppol. KSeF cannot carry them, so a request with files and <c>targetNetwork</c> <c>ksef</c> is refused. A signed XML cannot take files, as they would break the signature.</description></item>
    /// </list>
    /// <para><b>Response behavior</b></para>
    /// <list type="bullet">
    /// <item><description>HTTP <c>200</c> with <c>data.status</c> <c>sending</c> means that the invoice was accepted and is sent in the background. It does not mean that the recipient has it.</description></item>
    /// <item><description>The final result is <c>delivered</c>, <c>failed</c> or <c>unconfirmed</c>. Get it with <c>GET /v1/peppol/invoice/{submissionId}</c>, or through your callback URL.</description></item>
    /// <item><description><c>unconfirmed</c> means that the network gave no answer, or did not confirm the delivery within an hour. The invoice may have been delivered, and the status still changes when the network reports the result. It is never sent again automatically. Check with the recipient before you send it again.</description></item>
    /// </list>
    /// <para><b>Repeating a request</b></para>
    /// <list type="bullet">
    /// <item><description>Send an <c>Idempotency-Key</c> header with a unique value per invoice, such as a UUID. When you get no response, repeat the request with the same key: you get the original submission and the invoice is not sent twice.</description></item>
    /// <item><description>Without the header, every accepted request is a new submission.</description></item>
    /// <item><description>A request that was refused with an error does not use up its key. To send a <c>failed</c> invoice again, use a new key.</description></item>
    /// </list>
    /// <para><b>Duplicate invoices</b></para>
    /// <list type="bullet">
    /// <item><description>With a Live key you send an invoice number (<c>number</c>, or <c>cbc:ID</c> in UBL) once. While an earlier submission with that number is <c>sending</c>, <c>delivered</c> or <c>unconfirmed</c>, the request gets HTTP <c>409</c> <c>duplicate_invoice</c> with the <c>submissionId</c> of that submission. After <c>failed</c>, you can send it again.</description></item>
    /// <item><description>XML that is identical to an invoice that was sent through bulk sending is refused in the same way, without a <c>submissionId</c>.</description></item>
    /// <item><description>To send an <c>unconfirmed</c> invoice again after the recipient said that it did not arrive, use the send history in Factuur Simpel.</description></item>
    /// <item><description>With a Test key you can send the same invoice number more than once.</description></item>
    /// </list>
    /// </remarks>
    public virtual Task<PeppolInvoiceResponse> SendInvoiceAsync(SendInvoiceParams parameters, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        return _http.RequestAsync<PeppolInvoiceResponse>(
            HttpMethod.Post,
            "/v1/peppol/invoice",
            body: parameters.Body,
            idempotencyKey: parameters.IdempotencyKey,
            cancellationToken: cancellationToken);
    }

    /// <summary>Get the status of a submitted invoice</summary>
    /// <remarks>
    /// <para>Returns the current status of one submission. Send an API key with the permission to request the status of e-invoices as a bearer token. A Test key only finds test submissions, a Live key only live ones.</para>
    /// <para>While the status is <c>sending</c>, <c>sent</c> says whether the invoice went out. The delivery after that often takes less than a minute, but sometimes several minutes. Wait a few seconds between requests, and stop when the status is <c>delivered</c>, <c>failed</c> or <c>unconfirmed</c>. Use a callback URL to hear about changes without asking.</para>
    /// <para>An invoice that you sent as a PDF is first <c>reading</c>. With <c>awaiting_approval</c>, <c>review</c> holds the invoice that we read, for you to check and approve.</para>
    /// </remarks>
    public virtual Task<PeppolInvoiceStatusResponse> GetStatusAsync(GetStatusParams parameters, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        return _http.RequestAsync<PeppolInvoiceStatusResponse>(
            HttpMethod.Get,
            $"/v1/peppol/invoice/{Http.Id(parameters.SubmissionId, nameof(parameters.SubmissionId))}",
            cancellationToken: cancellationToken);
    }

    /// <summary>Submit one PDF invoice to Peppol</summary>
    /// <remarks>
    /// <para>Reads an invoice or credit note from a PDF, makes a UBL invoice of it and sends that through Peppol with the PDF in it. Use this route when your software makes no UBL. When it does, send the UBL with <c>POST /v1/peppol/invoice</c>: then nothing has to be read.</para>
    /// <para><b>What happens</b></para>
    /// <list type="number">
    /// <item><description>The answer comes at once, with the status <c>reading</c>. Reading a PDF usually takes less than a minute, and longer when many are waiting.</description></item>
    /// <item><description>The status becomes <c>awaiting_approval</c>. Your callback URL and <c>GET /v1/peppol/invoice/{submissionId}</c> give the invoice as data in <c>review</c>, with every problem that we found.</description></item>
    /// <item><description>Compare <c>review.invoice</c> with the PDF and approve it with <c>POST /v1/peppol/invoice/{submissionId}/approve</c>, with corrections when something is wrong. From then on it goes like any other invoice: <c>sending</c>, and then <c>delivered</c>, <c>failed</c> or <c>unconfirmed</c>.</description></item>
    /// </list>
    /// <para><b>Sending immediately</b></para>
    /// <list type="bullet">
    /// <item><description>We can make mistakes when we read a PDF, and an invoice that was sent cannot be taken back. That is why <c>sendImmediately</c> is <c>false</c> by default.</description></item>
    /// <item><description>With <c>sendImmediately</c> <c>true</c>, the invoice goes out without your approval, but only when our checks find nothing: the lines add up to the total on the PDF, the sender is your company, the number was not sent before, the customer receives invoices on Peppol and your balance is enough. Otherwise it still waits for your approval, so always handle <c>awaiting_approval</c>.</description></item>
    /// <item><description>These checks do not see every mistake, such as a wrong description or due date.</description></item>
    /// </list>
    /// <para><b>The PDF</b></para>
    /// <list type="bullet">
    /// <item><description>One invoice or credit note in each PDF, in euros, at most 5 MB before base64 and 20 pages, without a password. A scan works when it is sharp.</description></item>
    /// <item><description>The sender on the PDF has to be your own company.</description></item>
    /// <item><description>We look for the Peppol ID of the customer on the PDF, in your earlier PDF invoices for this customer, and by its company registration number and VAT number. When that finds nothing and the KVK number of a Dutch customer is missing, we look the number up in the Dutch business register, and only use it when exactly one company with that name is registered at that address.</description></item>
    /// <item><description>A PDF that holds no invoice gets the status <c>failed</c> with the reason in <c>errorMessage</c>.</description></item>
    /// </list>
    /// <para><b>Limits</b></para>
    /// <list type="bullet">
    /// <item><description>You have 7 days to approve an invoice. After that it is <c>failed</c> and you send the PDF again.</description></item>
    /// <item><description>At most 500 PDFs in 24 hours can stay without being sent. Test and Live count separately.</description></item>
    /// </list>
    /// <para><b>Repeating a request</b></para>
    /// <list type="bullet">
    /// <item><description>Send an <c>Idempotency-Key</c> header with a unique value per invoice, such as a UUID. When you get no response, repeat the request with the same key: you get the original submission.</description></item>
    /// </list>
    /// <para><b>Test and Live</b></para>
    /// <list type="bullet">
    /// <item><description>A Test key reads the PDF and checks it as a Live key does. When you approve it, the invoice goes to your own company and never to the customer.</description></item>
    /// <item><description>A PDF invoice costs more than a UBL invoice, and only when it was sent with a Live key. The prices are in Factuur Simpel.</description></item>
    /// </list>
    /// </remarks>
    public virtual Task<PeppolPdfInvoiceResponse> SendPdfAsync(SendPdfParams parameters, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        return _http.RequestAsync<PeppolPdfInvoiceResponse>(
            HttpMethod.Post,
            "/v1/peppol/invoice/pdf",
            body: parameters.Body,
            idempotencyKey: parameters.IdempotencyKey,
            cancellationToken: cancellationToken);
    }

    /// <summary>Approve a PDF invoice and send it</summary>
    /// <remarks>
    /// <para>Sends an invoice that we read from a PDF and that has the status <c>awaiting_approval</c>.</para>
    /// <list type="bullet">
    /// <item><description>Without <c>invoice</c> in the request, it goes out as we read it. That works when <c>review.canApprove</c> is <c>true</c>.</description></item>
    /// <item><description>When something is wrong, take <c>review.invoice</c>, change it and send it back whole as <c>invoice</c>. We check it again.</description></item>
    /// <item><description>When the customer has no Peppol ID yet, fill in <c>invoice.customer.peppolId</c>, such as <c>0106:00844444</c>. We remember it for the next PDF invoice for this customer, for Test and Live apart.</description></item>
    /// <item><description>With <c>invoice_has_problems</c>, nothing was sent or changed. Correct what <c>problems</c> names with <c>blocking</c> <c>true</c> and approve the invoice again.</description></item>
    /// <item><description>An invoice goes out once. When you repeat the request because you got no response, you can get <c>not_awaiting_approval</c>: request the status with <c>GET /v1/peppol/invoice/{submissionId}</c> to see that it was sent.</description></item>
    /// </list>
    /// </remarks>
    public virtual Task<PeppolPdfInvoiceResponse> ApprovePdfAsync(ApprovePdfParams parameters, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        return _http.RequestAsync<PeppolPdfInvoiceResponse>(
            HttpMethod.Post,
            $"/v1/peppol/invoice/{Http.Id(parameters.SubmissionId, nameof(parameters.SubmissionId))}/approve",
            body: parameters.Body,
            cancellationToken: cancellationToken);
    }

    /// <summary>List received documents</summary>
    /// <remarks>
    /// <para>The invoices and credit notes that you received through Peppol, the last one first. Send an API key with the permission to receive documents as a bearer token. A Test key only finds test documents, a Live key only live ones.</para>
    /// <para>You get the documents that arrived after you turned on receiving with the API, for 30 days. This list is free. With <c>fetched=false</c> you only get the documents that your software did not get yet.</para>
    /// </remarks>
    public virtual Task<PeppolReceivedDocumentsResponse> ListReceivedDocumentsAsync(ListReceivedDocumentsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        return _http.RequestAsync<PeppolReceivedDocumentsResponse>(
            HttpMethod.Get,
            "/v1/peppol/received-documents",
            query: [("fetched", parameters?.Fetched), ("limit", parameters?.Limit), ("cursor", parameters?.Cursor)],
            cancellationToken: cancellationToken);
    }

    /// <summary>The same from all pages: <c>await foreach (var item in peppol.ListReceivedDocumentsAllAsync())</c>.</summary>
    public virtual async IAsyncEnumerable<PeppolReceivedDocumentListItem> ListReceivedDocumentsAllAsync(
        ListReceivedDocumentsAllParams? parameters = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        string? cursor = null;
        do
        {
            var page = await ListReceivedDocumentsAsync(
                new() { Fetched = parameters?.Fetched, Limit = 100, Cursor = cursor },
                cancellationToken).ConfigureAwait(false);
            foreach (var item in page.Data)
            {
                yield return item;
            }
            cursor = page.NextCursor;
        }
        while (!string.IsNullOrEmpty(cursor));
    }

    /// <summary>Get a received document</summary>
    /// <remarks>
    /// <para>One received document with links to its UBL file and a PDF, the same as in the webhook <c>peppol.document.received</c>.</para>
    /// <para>With a Live key you pay for a document at the first request for it, the same as for one document that you send. You pay once per document, also when your webhook or an email address gets it too. When you pay from a balance that is too low, you get <c>insufficient_balance</c> and pay nothing. Asking for it again is free, and so is all that you do with a Test key.</para>
    /// </remarks>
    public virtual Task<PeppolReceivedDocumentResponse> GetReceivedDocumentAsync(GetReceivedDocumentParams parameters, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        return _http.RequestAsync<PeppolReceivedDocumentResponse>(
            HttpMethod.Get,
            $"/v1/peppol/received-documents/{Http.Id(parameters.DocumentId, nameof(parameters.DocumentId))}",
            cancellationToken: cancellationToken);
    }

    /// <summary>Check a Test key with a fixed sample invoice</summary>
    /// <remarks>
    /// <para>The first request for a new integration: it shows that your Test key works. The answer is always the same invented invoice. It reads nothing from your account and sends nothing.</para>
    /// <para>Any Test key works, whatever its permissions. A key without a permission for the Peppol API needs a plan with API access.</para>
    /// </remarks>
    public virtual Task<SampleInvoicesResponse> ListTestInvoicesAsync(CancellationToken cancellationToken = default)
    {
        return _http.RequestAsync<SampleInvoicesResponse>(
            HttpMethod.Get,
            "/v1/test/invoices",
            cancellationToken: cancellationToken);
    }
}

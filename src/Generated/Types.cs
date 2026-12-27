// Generated; do not edit.

using System.Text.Json.Serialization;

namespace EasyPeppol;

/// <summary>The parameters of <c>SendInvoiceAsync</c>.</summary>
public sealed class SendInvoiceParams
{
    /// <summary>Send one of the two: <c>details</c>, with the customer and the lines of the invoice or credit note, or <c>xml</c>, with your own UBL invoice in base64. With <c>xml</c>, <c>targetNetwork</c> is optional and defaults to <c>auto</c>, which picks the best supported network of the recipient. Use <c>peppol</c> or <c>ksef</c> to choose the network yourself. With a Test key, the network is always <c>peppol</c>.</summary>
    public required SendInvoiceBody Body { get; set; }

    /// <summary>A unique value per invoice, such as a UUID, that makes it safe to repeat the request. Test and Live API keys have separate values.</summary>
    public string? IdempotencyKey { get; set; }
}

/// <summary>The parameters of <c>GetStatusAsync</c>.</summary>
public sealed class GetStatusParams
{
    /// <summary>The <c>submissionId</c> that you got when you sent the invoice, a UUID.</summary>
    public required string SubmissionId { get; set; }
}

/// <summary>The parameters of <c>SendPdfAsync</c>.</summary>
public sealed class SendPdfParams
{
    /// <summary>The PDF in base64. <c>sendImmediately</c> is optional and <c>false</c> by default.</summary>
    public required PeppolPdfInvoiceRequest Body { get; set; }

    /// <summary>A unique value per invoice, such as a UUID, that makes it safe to repeat the request. Test and Live API keys have separate values.</summary>
    public string? IdempotencyKey { get; set; }
}

/// <summary>The parameters of <c>ApprovePdfAsync</c>.</summary>
public sealed class ApprovePdfParams
{
    /// <summary>The <c>submissionId</c> that you got when you sent the PDF.</summary>
    public required string SubmissionId { get; set; }

    /// <summary>Leave out <c>invoice</c>, or the whole body, when the invoice is right.</summary>
    public PeppolPdfInvoiceApproval? Body { get; set; }
}

/// <summary>The parameters of <c>ListReceivedDocumentsAsync</c>.</summary>
public sealed class ListReceivedDocumentsParams
{
    /// <summary><c>false</c> gives only the documents that your software did not get yet, <c>true</c> only the others. Leave it out for all.</summary>
    public bool? Fetched { get; set; }

    /// <summary>How many documents to return. Default: <c>25</c>.</summary>
    public int? Limit { get; set; }

    /// <summary>The <c>nextCursor</c> of the previous page. Leave it out for the first page, and keep <c>fetched</c> the same on every page.</summary>
    public string? Cursor { get; set; }
}

/// <summary>The parameters of <c>ListReceivedDocumentsAllAsync</c>.</summary>
public sealed class ListReceivedDocumentsAllParams
{
    /// <summary><c>false</c> gives only the documents that your software did not get yet, <c>true</c> only the others. Leave it out for all.</summary>
    public bool? Fetched { get; set; }
}

/// <summary>The parameters of <c>GetReceivedDocumentAsync</c>.</summary>
public sealed class GetReceivedDocumentParams
{
    /// <summary>The <c>documentId</c> of the list or the webhook, a UUID.</summary>
    public required string DocumentId { get; set; }
}

/// <summary>A <see cref="PeppolInvoiceDetailsRequest"/> or a <see cref="PeppolInvoiceRequest"/>.</summary>
public abstract class SendInvoiceBody : ApiObject
{
    private protected SendInvoiceBody()
    {
    }
}

public sealed class ApiFieldError : ApiObject
{
    /// <summary>
    /// <para>The field with the error, as a path from the request body such as <c>attachments[0].filename</c>, or the name of a header or path parameter.</para>
    /// <para>Example: <c>attachments[0].filename</c></para>
    /// </summary>
    [JsonPropertyName("field")]
    public required string Field { get; set; }

    /// <summary>
    /// <para>What is wrong with it.</para>
    /// <para>Example: <c>filename must not contain a path or a line break</c></para>
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; set; }
}

public sealed class PeppolInvoiceAttachment : ApiObject
{
    /// <summary>
    /// <para>The file name that the recipient sees. Its extension must match the file: <c>.pdf</c>, <c>.png</c>, <c>.jpg</c>, <c>.jpeg</c>, <c>.csv</c>, <c>.xlsx</c> or <c>.ods</c>.</para>
    /// <para>Example: <c>work-order-1001.pdf</c></para>
    /// </summary>
    [JsonPropertyName("filename")]
    public required string Filename { get; set; }

    /// <summary>Base64-encoded content of a PDF, PNG, JPEG, CSV, XLSX or ODS file, the file types of Peppol BIS Billing 3.0. A spreadsheet with macros is refused.</summary>
    [JsonPropertyName("content")]
    public required string Content { get; set; }

    /// <summary>
    /// <para>A short description that the recipient sees with the file, such as <c>Work order</c>.</para>
    /// <para>Example: <c>Work order</c></para>
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

public sealed class PeppolInvoiceRequest : SendInvoiceBody
{
    /// <summary>Base64-encoded content of a single UBL XML invoice document (ZIP is not supported).</summary>
    [JsonPropertyName("xml")]
    public required string Xml { get; set; }

    /// <summary>
    /// <para>Optional routing preference. Defaults to <c>auto</c> (recommended). With a Test key, the network is always <c>peppol</c>.</para>
    /// <para>Default: <c>auto</c></para>
    /// <para>Example: <c>auto</c></para>
    /// <para>One of <c>auto</c>, <c>peppol</c>, <c>ksef</c>.</para>
    /// </summary>
    [JsonPropertyName("targetNetwork")]
    public string? TargetNetwork { get; set; }

    /// <summary>Optional base64-encoded PDF of the invoice. We add it to the UBL invoice before the files that the XML already has, named after the invoice number, such as <c>ABCD.0001.pdf</c>. Leave it out when the XML already holds the invoice PDF.</summary>
    [JsonPropertyName("pdf")]
    public string? Pdf { get; set; }

    /// <summary>Optional supporting documents, such as a work order. We add them to the UBL invoice after the files that the XML already has. At most 10 files, and the invoice can hold at most 10 files in all, <c>pdf</c> and the files of the XML included; with <c>pdf</c>, at most 10 MB together before base64.</summary>
    [JsonPropertyName("attachments")]
    public IList<PeppolInvoiceAttachment>? Attachments { get; set; }
}

public sealed class PeppolInvoiceCustomer : ApiObject
{
    /// <summary>
    /// <para>The name of the company.</para>
    /// <para>Example: <c>Klant A</c></para>
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// <para>The street and house number.</para>
    /// <para>Example: <c>Klantweg 10</c></para>
    /// </summary>
    [JsonPropertyName("street")]
    public required string Street { get; set; }

    /// <summary>
    /// <para>The postal code. Required from a company in the Netherlands to a customer in the Netherlands.</para>
    /// <para>Example: <c>3511 AA</c></para>
    /// </summary>
    [JsonPropertyName("zip")]
    public string? Zip { get; set; }

    /// <summary>
    /// <para>The city.</para>
    /// <para>Example: <c>Utrecht</c></para>
    /// </summary>
    [JsonPropertyName("city")]
    public required string City { get; set; }

    /// <summary>
    /// <para>The country as an ISO 3166-1 alpha-2 code.</para>
    /// <para>Example: <c>NL</c></para>
    /// </summary>
    [JsonPropertyName("country")]
    public required string Country { get; set; }

    /// <summary>
    /// <para>The company registration number: a KVK number or OIN in the Netherlands, an enterprise number in Belgium.</para>
    /// <para>Example: <c>87654321</c></para>
    /// </summary>
    [JsonPropertyName("companyNumber")]
    public string? CompanyNumber { get; set; }

    /// <summary>
    /// <para>The VAT number, with its country code. Required with <c>zeroVatReason</c> <c>reverse_charge</c> or <c>intra_community</c>.</para>
    /// <para>Example: <c>NL000923456B26</c></para>
    /// </summary>
    [JsonPropertyName("vatNumber")]
    public string? VatNumber { get; set; }

    /// <summary>
    /// <para>The Peppol ID that the invoice goes to, as the scheme and the number. Left out, it is the one that <c>companyNumber</c> or <c>vatNumber</c> stands for, such as <c>0106:87654321</c> for KVK number 87654321.</para>
    /// <para>Example: <c>0106:87654321</c></para>
    /// </summary>
    [JsonPropertyName("peppolId")]
    public string? PeppolId { get; set; }
}

public sealed class PeppolInvoiceLine : ApiObject
{
    /// <summary>
    /// <para>What the line is for. The first row is the name of the item, the rows below it are its description.</para>
    /// <para>Example: <c>Advies</c></para>
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; set; }

    /// <summary>
    /// <para>The quantity. Left out, it is 1.</para>
    /// <para>Example: <c>2</c></para>
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal? Quantity { get; set; }

    /// <summary>
    /// <para>UN/ECE code of the unit, such as <c>HUR</c> for an hour, or null for no unit</para>
    /// <para>Example: <c>HUR</c></para>
    /// <para>One of <c>HUR</c>, <c>DAY</c>, <c>WEE</c>, <c>MON</c>, <c>ANN</c>, <c>H87</c>, <c>KMT</c>, <c>MTR</c>, <c>MTK</c>, <c>MTQ</c>, <c>KGM</c>, <c>LTR</c>.</para>
    /// </summary>
    [JsonPropertyName("unit")]
    public string? Unit { get; set; }

    /// <summary>
    /// <para>The price of one unit in euros, before the discount of the line. Negative on a line that takes an amount off, such as a deposit that you invoiced before.</para>
    /// <para>Example: <c>50</c></para>
    /// </summary>
    [JsonPropertyName("unitPrice")]
    public required decimal UnitPrice { get; set; }

    /// <summary>
    /// <para>The VAT rate, as a percentage. With 0, <c>zeroVatReason</c> says why.</para>
    /// <para>Example: <c>21</c></para>
    /// </summary>
    [JsonPropertyName("vatRate")]
    public required decimal VatRate { get; set; }

    /// <summary>
    /// <para>A discount on this line, as a percentage.</para>
    /// <para>Example: <c>10</c></para>
    /// </summary>
    [JsonPropertyName("discountPercent")]
    public decimal? DiscountPercent { get; set; }

    /// <summary>
    /// <para>A discount on this line, as an amount instead of a percentage. It includes VAT when the prices do.</para>
    /// <para>Example: <c>25</c></para>
    /// </summary>
    [JsonPropertyName("discountAmount")]
    public decimal? DiscountAmount { get; set; }
}

public sealed class PeppolInvoiceDetails : ApiObject
{
    /// <summary>
    /// <para>Whether it is an invoice or a credit note. Give all amounts of a credit note as positive amounts.</para>
    /// <para>Default: <c>invoice</c></para>
    /// <para>Example: <c>invoice</c></para>
    /// <para>One of <c>invoice</c>, <c>credit_note</c>.</para>
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// <para>The number of the invoice or credit note. With a Live key you send each number once.</para>
    /// <para>Example: <c>ABCD.0001</c></para>
    /// </summary>
    [JsonPropertyName("number")]
    public required string Number { get; set; }

    /// <summary>
    /// <para>The invoice date.</para>
    /// <para>Example: <c>2027-01-15</c></para>
    /// </summary>
    [JsonPropertyName("issueDate")]
    public required DateOnly IssueDate { get; set; }

    /// <summary>
    /// <para>The day on which it has to be paid. Required when there is an amount to pay, unless you collect it with <c>payment</c> <c>direct_debit</c>.</para>
    /// <para>Example: <c>2027-01-29</c></para>
    /// </summary>
    [JsonPropertyName("dueDate")]
    public DateOnly? DueDate { get; set; }

    /// <summary>
    /// <para>The day on which you delivered. Required with <c>zeroVatReason</c> <c>intra_community</c>.</para>
    /// <para>Example: <c>2027-01-14</c></para>
    /// </summary>
    [JsonPropertyName("deliveryDate")]
    public DateOnly? DeliveryDate { get; set; }

    /// <summary>
    /// <para>The order number or other reference of the customer. Peppol asks for one, so without it the customer gets the number of the invoice as the reference. Required for a Dutch government body, whose Peppol ID starts with <c>0190:</c>.</para>
    /// <para>Example: <c>PO-1</c></para>
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; set; }

    /// <summary>
    /// <para>The number of the invoice that a credit note is about. Required on a credit note, and only there.</para>
    /// <para>Example: <c>ABCD.0001</c></para>
    /// </summary>
    [JsonPropertyName("creditedInvoice")]
    public string? CreditedInvoice { get; set; }

    /// <summary>The company that gets the invoice.</summary>
    [JsonPropertyName("customer")]
    public required PeppolInvoiceCustomer Customer { get; set; }

    /// <summary>The lines of the invoice. We calculate the totals and VAT.</summary>
    [JsonPropertyName("lines")]
    public required IList<PeppolInvoiceLine> Lines { get; set; }

    /// <summary>
    /// <para>Whether the prices and discount amounts include VAT. Left out, they do not.</para>
    /// <para>Example: <c>false</c></para>
    /// </summary>
    [JsonPropertyName("pricesIncludeVat")]
    public bool? PricesIncludeVat { get; set; }

    /// <summary>
    /// <para>A discount on the whole invoice, as a percentage.</para>
    /// <para>Example: <c>10</c></para>
    /// </summary>
    [JsonPropertyName("discountPercent")]
    public decimal? DiscountPercent { get; set; }

    /// <summary>
    /// <para>A discount on the whole invoice, as an amount instead of a percentage. It includes VAT when the prices do.</para>
    /// <para>Example: <c>25</c></para>
    /// </summary>
    [JsonPropertyName("discountAmount")]
    public decimal? DiscountAmount { get; set; }

    /// <summary>
    /// <para>Why the lines with <c>vatRate</c> 0 have no VAT. Required when there is such a line. <c>reverse_charge</c>: the customer pays the VAT. <c>intra_community</c>: goods to a company in another EU country. <c>export</c>: goods to a country outside the EU. <c>exempt</c>: what you sell is exempt, or your company uses a small business scheme. <c>zero_rate</c>: the rate is 0%.</para>
    /// <para>Example: <c>reverse_charge</c></para>
    /// <para>One of <c>reverse_charge</c>, <c>intra_community</c>, <c>export</c>, <c>exempt</c>, <c>zero_rate</c>.</para>
    /// </summary>
    [JsonPropertyName("zeroVatReason")]
    public string? ZeroVatReason { get; set; }

    /// <summary>
    /// <para>The sentence on the invoice that says why there is no VAT, such as the article of the law. Left out, we use the usual one for <c>zeroVatReason</c>. Not with <c>zero_rate</c>, which has none.</para>
    /// <para>Example: <c>Btw verlegd</c></para>
    /// </summary>
    [JsonPropertyName("zeroVatText")]
    public string? ZeroVatText { get; set; }

    /// <summary>
    /// <para>How the customer pays: by <c>transfer</c> to your <c>iban</c>, or by <c>direct_debit</c>, when you collect it.</para>
    /// <para>Default: <c>transfer</c></para>
    /// <para>Example: <c>transfer</c></para>
    /// <para>One of <c>transfer</c>, <c>direct_debit</c>.</para>
    /// </summary>
    [JsonPropertyName("payment")]
    public string? Payment { get; set; }

    /// <summary>
    /// <para>The IBAN that the customer pays to. Required for a company in the Netherlands when there is an amount to transfer.</para>
    /// <para>Example: <c>NL91ABNA0417164300</c></para>
    /// </summary>
    [JsonPropertyName("iban")]
    public string? Iban { get; set; }

    /// <summary>
    /// <para>What the customer has to mention with the payment, such as a Belgian structured communication. Left out, it is the number of the invoice. It goes with your <c>iban</c>, so not with a direct debit.</para>
    /// <para>Example: <c>+++090/9337/55493+++</c></para>
    /// </summary>
    [JsonPropertyName("paymentReference")]
    public string? PaymentReference { get; set; }

    /// <summary>
    /// <para>What the customer already paid, including VAT. Only on an invoice.</para>
    /// <para>Example: <c>25</c></para>
    /// </summary>
    [JsonPropertyName("paid")]
    public decimal? Paid { get; set; }

    /// <summary>
    /// <para>A text for the customer on the invoice.</para>
    /// <para>Example: <c>Bedankt voor uw opdracht.</c></para>
    /// </summary>
    [JsonPropertyName("note")]
    public string? Note { get; set; }

    /// <summary>
    /// <para>The language of the PDF that we make and of the standard texts. Left out, it is Dutch for a customer in the Netherlands or Belgium and English for any other.</para>
    /// <para>Example: <c>nl</c></para>
    /// <para>One of <c>nl</c>, <c>en</c>.</para>
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }
}

public sealed class PeppolInvoiceDetailsRequest : SendInvoiceBody
{
    /// <summary>The invoice or credit note, instead of a UBL file in <c>xml</c>. We make the UBL. The sender is the company of the API key, with the details from the settings of the app.</summary>
    [JsonPropertyName("details")]
    public required PeppolInvoiceDetails Details { get; set; }

    /// <summary>Optional base64-encoded PDF of the invoice for the recipient. Left out, we make one from <c>details</c>.</summary>
    [JsonPropertyName("pdf")]
    public string? Pdf { get; set; }

    /// <summary>Optional supporting documents, such as a work order. At most 9 files, as the PDF of the invoice is one of the 10 that an invoice can hold; with the PDF, at most 10 MB together before base64.</summary>
    [JsonPropertyName("attachments")]
    public IList<PeppolInvoiceAttachment>? Attachments { get; set; }
}

public sealed class PeppolInvoiceResponseData : ApiObject
{
    /// <summary>
    /// <para>Server-generated submission identifier</para>
    /// <para>Example: <c>bd9f47f3-7bc4-4760-a1dc-8c33df6496f3</c></para>
    /// </summary>
    [JsonPropertyName("submissionId")]
    public required string SubmissionId { get; set; }

    /// <summary>
    /// <para>Whether the invoice was accepted for sending. <c>false</c> only for a repeated request of which the submission is <c>failed</c> or <c>unconfirmed</c></para>
    /// <para>Example: <c>true</c></para>
    /// </summary>
    [JsonPropertyName("success")]
    public required bool Success { get; set; }

    /// <summary>
    /// <para>Always <c>sending</c> for a new submission. A repeated request with the same <c>Idempotency-Key</c> returns the current status of the original submission</para>
    /// <para>Example: <c>sending</c></para>
    /// <para>One of <c>sending</c>, <c>delivered</c>, <c>failed</c>, <c>unconfirmed</c>.</para>
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; set; }

    /// <summary>Present when status is <c>failed</c> or <c>unconfirmed</c>; contains a user-facing reason</summary>
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; set; }
}

public sealed class PeppolInvoiceResponse : ApiObject
{
    [JsonPropertyName("data")]
    public required PeppolInvoiceResponseData Data { get; set; }
}

public sealed class ReadInvoiceParty : ApiObject
{
    /// <summary>
    /// <para>The name of the company.</para>
    /// <para>Example: <c>Klant A</c></para>
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// <para>The street and house number.</para>
    /// <para>Example: <c>Parklaan 45</c></para>
    /// </summary>
    [JsonPropertyName("street")]
    public required string Street { get; set; }

    /// <summary>
    /// <para>The postal code.</para>
    /// <para>Example: <c>3561 LM</c></para>
    /// </summary>
    [JsonPropertyName("zip")]
    public required string Zip { get; set; }

    /// <summary>
    /// <para>The city.</para>
    /// <para>Example: <c>Utrecht</c></para>
    /// </summary>
    [JsonPropertyName("city")]
    public required string City { get; set; }

    /// <summary>
    /// <para>The country as an ISO 3166-1 alpha-2 code, or empty when unknown.</para>
    /// <para>Example: <c>NL</c></para>
    /// </summary>
    [JsonPropertyName("country")]
    public required string Country { get; set; }

    /// <summary>
    /// <para>The VAT number, with its country code.</para>
    /// <para>Example: <c>NL000923456B26</c></para>
    /// </summary>
    [JsonPropertyName("vatNumber")]
    public required string VatNumber { get; set; }

    /// <summary>
    /// <para>The company registration number, such as a KVK number or a Belgian enterprise number.</para>
    /// <para>Example: <c>00844444</c></para>
    /// </summary>
    [JsonPropertyName("companyNumber")]
    public required string CompanyNumber { get; set; }

    /// <summary>
    /// <para>The Peppol ID, as the scheme and the number. Empty when unknown.</para>
    /// <para>Example: <c>0106:00844444</c></para>
    /// </summary>
    [JsonPropertyName("peppolId")]
    public required string PeppolId { get; set; }
}

public sealed class ReadInvoiceLine : ApiObject
{
    /// <summary>
    /// <para>What the line is for.</para>
    /// <para>Example: <c>Advies</c></para>
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; set; }

    /// <summary>
    /// <para>The quantity.</para>
    /// <para>Example: <c>2</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("quantity")]
    public required decimal? Quantity { get; set; }

    /// <summary>
    /// <para>The unit, as the PDF shows it.</para>
    /// <para>Example: <c>uur</c></para>
    /// </summary>
    [JsonPropertyName("unit")]
    public required string Unit { get; set; }

    /// <summary>
    /// <para>The price of one unit, before the discount of the line.</para>
    /// <para>Example: <c>50</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("unitPrice")]
    public required decimal? UnitPrice { get; set; }

    /// <summary>
    /// <para>The discount on this line, as a percentage.</para>
    /// <para>Example: <c>null</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("discountPercent")]
    public required decimal? DiscountPercent { get; set; }

    /// <summary>
    /// <para>The VAT rate, as a percentage.</para>
    /// <para>Example: <c>21</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("vatRate")]
    public required decimal? VatRate { get; set; }

    /// <summary>
    /// <para>The amount of the line, after its discount.</para>
    /// <para>Example: <c>100</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("amount")]
    public required decimal? Amount { get; set; }
}

public sealed class ReadInvoiceVat : ApiObject
{
    /// <summary>
    /// <para>The VAT rate, as a percentage.</para>
    /// <para>Example: <c>21</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("rate")]
    public required decimal? Rate { get; set; }

    /// <summary>
    /// <para>The amount that this VAT is calculated on.</para>
    /// <para>Example: <c>100</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("base")]
    public required decimal? Base { get; set; }

    /// <summary>
    /// <para>The VAT.</para>
    /// <para>Example: <c>21</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("amount")]
    public required decimal? Amount { get; set; }
}

public sealed class ReadInvoice : ApiObject
{
    /// <summary>
    /// <para>Whether it is an invoice or a credit note. All amounts of a credit note are positive.</para>
    /// <para>Example: <c>invoice</c></para>
    /// <para>One of <c>invoice</c>, <c>credit_note</c>.</para>
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    /// <summary>
    /// <para>The invoice number.</para>
    /// <para>Example: <c>ABCD.0001</c></para>
    /// </summary>
    [JsonPropertyName("number")]
    public required string Number { get; set; }

    /// <summary>
    /// <para>The invoice date. As YYYY-MM-DD, or empty when unknown.</para>
    /// <para>Example: <c>2027-01-15</c></para>
    /// </summary>
    [JsonPropertyName("issueDate")]
    public required string IssueDate { get; set; }

    /// <summary>
    /// <para>The day on which it has to be paid. As YYYY-MM-DD, or empty when unknown.</para>
    /// <para>Example: <c>2027-01-29</c></para>
    /// </summary>
    [JsonPropertyName("dueDate")]
    public required string DueDate { get; set; }

    /// <summary>
    /// <para>The currency as an ISO 4217 code. Only <c>EUR</c> can be sent.</para>
    /// <para>Example: <c>EUR</c></para>
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    /// <summary>
    /// <para>The reference or order number of the customer, which Dutch government bodies need.</para>
    /// <para>Example: <c>PO-77</c></para>
    /// </summary>
    [JsonPropertyName("reference")]
    public required string Reference { get; set; }

    /// <summary>On a credit note, the number of the invoice that it credits.</summary>
    [JsonPropertyName("creditedInvoice")]
    public required string CreditedInvoice { get; set; }

    /// <summary>The company that sends the invoice, which has to be your own. It cannot be changed: we use the details of your account.</summary>
    [JsonPropertyName("supplier")]
    public required ReadInvoiceParty Supplier { get; set; }

    /// <summary>The customer. The invoice goes to its <c>peppolId</c>.</summary>
    [JsonPropertyName("customer")]
    public required ReadInvoiceParty Customer { get; set; }

    /// <summary>
    /// <para>Whether the prices of the lines include VAT.</para>
    /// <para>Example: <c>false</c></para>
    /// </summary>
    [JsonPropertyName("pricesIncludeVat")]
    public required bool PricesIncludeVat { get; set; }

    /// <summary>The lines of the invoice.</summary>
    [JsonPropertyName("lines")]
    public required IList<ReadInvoiceLine> Lines { get; set; }

    /// <summary>
    /// <para>A discount on the whole invoice, as a percentage.</para>
    /// <para>Example: <c>null</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("discountPercent")]
    public required decimal? DiscountPercent { get; set; }

    /// <summary>
    /// <para>A discount on the whole invoice, as an amount.</para>
    /// <para>Example: <c>null</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("discountAmount")]
    public required decimal? DiscountAmount { get; set; }

    /// <summary>The VAT for each rate, as the PDF shows it.</summary>
    [JsonPropertyName("vat")]
    public required IList<ReadInvoiceVat> Vat { get; set; }

    /// <summary>
    /// <para>The total without VAT, as the PDF shows it.</para>
    /// <para>Example: <c>100</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("totalExclVat")]
    public required decimal? TotalExclVat { get; set; }

    /// <summary>
    /// <para>The VAT, as the PDF shows it.</para>
    /// <para>Example: <c>21</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("totalVat")]
    public required decimal? TotalVat { get; set; }

    /// <summary>
    /// <para>The total with VAT, as the PDF shows it. We compare the lines with it.</para>
    /// <para>Example: <c>121</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("totalInclVat")]
    public required decimal? TotalInclVat { get; set; }

    /// <summary>
    /// <para>What the customer already paid.</para>
    /// <para>Example: <c>null</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("paid")]
    public required decimal? Paid { get; set; }

    /// <summary>
    /// <para>What the customer still has to pay, as the PDF shows it.</para>
    /// <para>Example: <c>null</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("amountDue")]
    public required decimal? AmountDue { get; set; }

    /// <summary>
    /// <para>Why a line has no VAT, or <c>none</c>. <c>intra_community</c> and <c>export</c> cannot be sent from a PDF yet.</para>
    /// <para>Example: <c>none</c></para>
    /// <para>One of <c>none</c>, <c>reverse_charge</c>, <c>intra_community</c>, <c>export</c>, <c>exempt</c>, <c>zero_rate</c>.</para>
    /// </summary>
    [JsonPropertyName("zeroVatReason")]
    public required string ZeroVatReason { get; set; }

    /// <summary>The sentence on the PDF that says why there is no VAT.</summary>
    [JsonPropertyName("zeroVatText")]
    public required string ZeroVatText { get; set; }

    /// <summary>
    /// <para>How the customer pays.</para>
    /// <para>Example: <c>transfer</c></para>
    /// <para>One of <c>transfer</c>, <c>direct_debit</c>.</para>
    /// </summary>
    [JsonPropertyName("payment")]
    public required string Payment { get; set; }

    /// <summary>
    /// <para>The IBAN that the customer pays to.</para>
    /// <para>Example: <c>NL91ABNA0417164300</c></para>
    /// </summary>
    [JsonPropertyName("iban")]
    public required string Iban { get; set; }

    /// <summary>The payment reference. Without one, we use the invoice number.</summary>
    [JsonPropertyName("paymentReference")]
    public required string PaymentReference { get; set; }
}

public sealed class PeppolPdfTotals : ApiObject
{
    /// <summary>
    /// <para>The total without VAT.</para>
    /// <para>Example: <c>100</c></para>
    /// </summary>
    [JsonPropertyName("exclVat")]
    public required decimal ExclVat { get; set; }

    /// <summary>
    /// <para>The VAT.</para>
    /// <para>Example: <c>21</c></para>
    /// </summary>
    [JsonPropertyName("vat")]
    public required decimal Vat { get; set; }

    /// <summary>
    /// <para>The total with VAT.</para>
    /// <para>Example: <c>121</c></para>
    /// </summary>
    [JsonPropertyName("inclVat")]
    public required decimal InclVat { get; set; }

    /// <summary>
    /// <para>What the customer still has to pay.</para>
    /// <para>Example: <c>121</c></para>
    /// </summary>
    [JsonPropertyName("amountDue")]
    public required decimal AmountDue { get; set; }
}

public sealed class PeppolPdfProblem : ApiObject
{
    /// <summary>
    /// <para>What is wrong, for your code. New codes can be added: handle a code that you do not know by <c>blocking</c>.</para>
    /// <para>Example: <c>recipient_missing</c></para>
    /// <para>One of <c>number</c>, <c>issue_date</c>, <c>issue_date_unusual</c>, <c>due_date</c>, <c>due_before_issue</c>, <c>currency</c>, <c>supplier_name</c>, <c>supplier_country</c>, <c>supplier_vat_number</c>, <c>customer_name</c>, <c>customer_country</c>, <c>customer_vat_number</c>, <c>customer_vat_number_invalid</c>, <c>customer_company_number_invalid</c>, <c>lines</c>, <c>line_description</c>, <c>line_incomplete</c>, <c>line_amount</c>, <c>total_missing</c>, <c>total_excl_vat</c>, <c>vat</c>, <c>total</c>, <c>total_rounding</c>, <c>amount_due</c>, <c>credit_note_negative</c>, <c>zero_vat_reason</c>, <c>zero_vat_unsupported</c>, <c>iban</c>, <c>payment_reference</c>, <c>supplier_other</c>, <c>supplier_number</c>, <c>supplier_details</c>, <c>recipient_missing</c>, <c>recipient_unconfirmed</c>, <c>reference</c>, <c>customer_address</c>, <c>customer_company_number</c>, <c>payment</c>, <c>number_twice</c>, <c>number_already_sent</c>.</para>
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; set; }

    /// <summary>
    /// <para>Where to solve it, as a path such as <c>invoice.lines[0].amount</c>.</para>
    /// <para>Example: <c>invoice.customer.peppolId</c></para>
    /// </summary>
    [JsonPropertyName("field")]
    public required string Field { get; set; }

    /// <summary>
    /// <para>The same in English, for a person. The text can change.</para>
    /// <para>Example: <c>The Peppol ID of the customer is unknown.</c></para>
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; set; }

    /// <summary>
    /// <para><c>true</c> when the invoice cannot be sent before you solve it, <c>false</c> when you only have to look at it.</para>
    /// <para>Example: <c>true</c></para>
    /// </summary>
    [JsonPropertyName("blocking")]
    public required bool Blocking { get; set; }
}

public sealed class PeppolPdfReview : ApiObject
{
    /// <summary>The invoice as we read it. Change what is wrong and send it back when you approve.</summary>
    [JsonPropertyName("invoice")]
    public required ReadInvoice Invoice { get; set; }

    /// <summary>What we calculated from the lines, in euros, and what goes to Peppol. Positive on a credit note too.</summary>
    [JsonPropertyName("totals")]
    public required PeppolPdfTotals Totals { get; set; }

    /// <summary>What we found when we checked the invoice.</summary>
    [JsonPropertyName("problems")]
    public required IList<PeppolPdfProblem> Problems { get; set; }

    /// <summary>
    /// <para>Whether you can approve the invoice as it is.</para>
    /// <para>Example: <c>true</c></para>
    /// </summary>
    [JsonPropertyName("canApprove")]
    public required bool CanApprove { get; set; }

    /// <summary>
    /// <para>Until when you can approve it. After that it is <c>failed</c>.</para>
    /// <para>Example: <c>2027-01-22T09:30:00.000Z</c></para>
    /// </summary>
    [JsonPropertyName("expiresAt")]
    public required DateTimeOffset ExpiresAt { get; set; }
}

public sealed class PeppolInvoiceStatusResponseData : ApiObject
{
    /// <summary>
    /// <para>Server-generated submission identifier</para>
    /// <para>Example: <c>bd9f47f3-7bc4-4760-a1dc-8c33df6496f3</c></para>
    /// </summary>
    [JsonPropertyName("submissionId")]
    public required string SubmissionId { get; set; }

    /// <summary>
    /// <para><c>sending</c>: queued or on its way. <c>delivered</c>: the recipient has it. <c>failed</c>: not delivered. <c>unconfirmed</c>: it may have been delivered, but the network gave no answer or did not confirm it within an hour; it is not sent again automatically. Only for an invoice that you sent as a PDF: <c>reading</c>, while we read it, and <c>awaiting_approval</c>, while it waits for your approval</para>
    /// <para>Example: <c>delivered</c></para>
    /// <para>One of <c>reading</c>, <c>awaiting_approval</c>, <c>sending</c>, <c>delivered</c>, <c>failed</c>, <c>unconfirmed</c>.</para>
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; set; }

    /// <summary>
    /// <para>Only while the status is <c>sending</c>: whether the invoice was sent. <c>true</c>: the network accepted it and is delivering it, which can still fail. <c>false</c>: the network has not confirmed that yet</para>
    /// <para>Example: <c>true</c></para>
    /// </summary>
    [JsonPropertyName("sent")]
    public bool? Sent { get; set; }

    /// <summary>Present when status is <c>failed</c> or <c>unconfirmed</c>; contains a user-facing reason</summary>
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; set; }

    /// <summary>The invoice that we read from the PDF. Only while the status is <c>awaiting_approval</c></summary>
    [JsonPropertyName("review")]
    public PeppolPdfReview? Review { get; set; }

    /// <summary>
    /// <para>When the submission was accepted</para>
    /// <para>Example: <c>2026-01-15T09:30:00.000Z</c></para>
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// <para>When the submission last changed</para>
    /// <para>Example: <c>2026-01-15T09:30:12.000Z</c></para>
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; set; }
}

public sealed class PeppolInvoiceStatusResponse : ApiObject
{
    [JsonPropertyName("data")]
    public required PeppolInvoiceStatusResponseData Data { get; set; }
}

public sealed class PeppolPdfInvoiceResponseData : ApiObject
{
    /// <summary>
    /// <para>Server-generated submission identifier</para>
    /// <para>Example: <c>bd9f47f3-7bc4-4760-a1dc-8c33df6496f3</c></para>
    /// </summary>
    [JsonPropertyName("submissionId")]
    public required string SubmissionId { get; set; }

    /// <summary>
    /// <para>Whether the invoice was accepted for sending. <c>false</c> only for a repeated request of which the submission is <c>failed</c> or <c>unconfirmed</c></para>
    /// <para>Example: <c>true</c></para>
    /// </summary>
    [JsonPropertyName("success")]
    public required bool Success { get; set; }

    /// <summary>Present when status is <c>failed</c> or <c>unconfirmed</c>; contains a user-facing reason</summary>
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// <para><c>reading</c> for a new PDF and <c>sending</c> for one that you approved. A repeated request with the same <c>Idempotency-Key</c> returns the current status of the original submission</para>
    /// <para>Example: <c>reading</c></para>
    /// <para>One of <c>reading</c>, <c>awaiting_approval</c>, <c>sending</c>, <c>delivered</c>, <c>failed</c>, <c>unconfirmed</c>.</para>
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; set; }
}

public sealed class PeppolPdfInvoiceResponse : ApiObject
{
    [JsonPropertyName("data")]
    public required PeppolPdfInvoiceResponseData Data { get; set; }
}

public sealed class PeppolPdfInvoiceRequest : ApiObject
{
    /// <summary>Base64-encoded PDF of one invoice or credit note, at most 5 MB before base64 and 20 pages. The recipient gets it with the invoice.</summary>
    [JsonPropertyName("pdf")]
    public required string Pdf { get; set; }

    /// <summary>
    /// <para>The file name that the recipient sees, which ends in <c>.pdf</c>. Without it we make one up.</para>
    /// <para>Example: <c>ABCD.0001.pdf</c></para>
    /// </summary>
    [JsonPropertyName("filename")]
    public string? Filename { get; set; }

    /// <summary>
    /// <para>Whether to send the invoice as soon as we read it, without your approval. We still do that only when our checks find nothing at all. Otherwise the invoice waits for your approval, as it does by default.</para>
    /// <para>Default: <c>false</c></para>
    /// <para>Example: <c>false</c></para>
    /// </summary>
    [JsonPropertyName("sendImmediately")]
    public bool? SendImmediately { get; set; }
}

public sealed class PeppolPdfInvoiceApproval : ApiObject
{
    /// <summary>The whole invoice as it has to be, when we read something wrong: <c>review.invoice</c> with your corrections. Without it, the invoice goes out as we read it. The sender, <c>supplier</c>, cannot be changed: what you send there is ignored.</summary>
    [JsonPropertyName("invoice")]
    public ReadInvoice? Invoice { get; set; }
}

public sealed class PeppolReceivedDocumentSupplier : ApiObject
{
    /// <summary>Example: <c>Leverancier A</c></summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("name")]
    public required string? Name { get; set; }

    /// <summary>Example: <c>NL123456789B01</c></summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("vatNumber")]
    public required string? VatNumber { get; set; }

    /// <summary>
    /// <para>The registration number of the company, such as a KVK number.</para>
    /// <para>Example: <c>12345678</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("companyNumber")]
    public required string? CompanyNumber { get; set; }
}

public sealed class PeppolReceivedDocumentUbl : ApiObject
{
    /// <summary>
    /// <para>Downloads the file, without an API key.</para>
    /// <para>Example: <c>https://api.example.com/v1/peppol/received-documents/q3Vb0y6mS1d8Jt5L/ubl</c></para>
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <summary>Example: <c>application/xml</c></summary>
    [JsonPropertyName("contentType")]
    public required string ContentType { get; set; }
}

public sealed class PeppolReceivedDocumentPdf : ApiObject
{
    /// <summary>
    /// <para>Downloads the file, without an API key.</para>
    /// <para>Example: <c>https://api.example.com/v1/peppol/received-documents/q3Vb0y6mS1d8Jt5L/pdf</c></para>
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <summary>Example: <c>application/pdf</c></summary>
    [JsonPropertyName("contentType")]
    public required string ContentType { get; set; }

    /// <summary>
    /// <para><c>supplier</c> for the PDF that came with the document, <c>generated</c> for one that we made of it.</para>
    /// <para>Example: <c>generated</c></para>
    /// <para>One of <c>supplier</c>, <c>generated</c>.</para>
    /// </summary>
    [JsonPropertyName("source")]
    public required string Source { get; set; }
}

public sealed class PeppolReceivedDocumentFiles : ApiObject
{
    /// <summary>The UBL file as the supplier sent it.</summary>
    [JsonPropertyName("ubl")]
    public required PeppolReceivedDocumentUbl Ubl { get; set; }

    /// <summary>The document as a PDF.</summary>
    [JsonPropertyName("pdf")]
    public required PeppolReceivedDocumentPdf Pdf { get; set; }

    /// <summary>
    /// <para>Until when the links work, and until when you can get the document.</para>
    /// <para>Example: <c>2027-02-14T09:42:11.202Z</c></para>
    /// </summary>
    [JsonPropertyName("expiresAt")]
    public required DateTimeOffset ExpiresAt { get; set; }
}

public sealed class PeppolReceivedDocument : ApiObject
{
    /// <summary>
    /// <para>The ID of the document, a UUID.</para>
    /// <para>Example: <c>6f1c2b1e-3a52-4c55-9f6d-2a7f0c9e8b10</c></para>
    /// </summary>
    [JsonPropertyName("documentId")]
    public required string DocumentId { get; set; }

    /// <summary>
    /// <para>Example: <c>invoice</c></para>
    /// <para>One of <c>invoice</c>, <c>credit_note</c>.</para>
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    /// <summary>
    /// <para>The number that the supplier gave it.</para>
    /// <para>Example: <c>ABCD.0001</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("number")]
    public required string? Number { get; set; }

    /// <summary>
    /// <para>When we received it.</para>
    /// <para>Example: <c>2027-01-15T09:42:11.202Z</c></para>
    /// </summary>
    [JsonPropertyName("receivedAt")]
    public required DateTimeOffset ReceivedAt { get; set; }

    /// <summary>
    /// <para>The date on the document.</para>
    /// <para>Example: <c>2027-01-15</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("issueDate")]
    public required DateOnly? IssueDate { get; set; }

    /// <summary>
    /// <para>Until when it can be paid.</para>
    /// <para>Example: <c>2027-02-14</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("dueDate")]
    public required DateOnly? DueDate { get; set; }

    /// <summary>
    /// <para>The currency of <c>total</c>.</para>
    /// <para>Example: <c>EUR</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("currency")]
    public required string? Currency { get; set; }

    /// <summary>
    /// <para>The total with VAT. The total of a credit note is positive too: <c>type</c> tells which it is.</para>
    /// <para>Example: <c>121</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("total")]
    public required decimal? Total { get; set; }

    /// <summary>Who sent it.</summary>
    [JsonPropertyName("supplier")]
    public required PeppolReceivedDocumentSupplier Supplier { get; set; }

    /// <summary>The document itself.</summary>
    [JsonPropertyName("files")]
    public required PeppolReceivedDocumentFiles Files { get; set; }
}

public sealed class PeppolReceivedDocumentResponse : ApiObject
{
    [JsonPropertyName("data")]
    public required PeppolReceivedDocument Data { get; set; }
}

public sealed class PeppolReceivedDocumentListItem : ApiObject
{
    /// <summary>
    /// <para>The ID of the document, a UUID.</para>
    /// <para>Example: <c>6f1c2b1e-3a52-4c55-9f6d-2a7f0c9e8b10</c></para>
    /// </summary>
    [JsonPropertyName("documentId")]
    public required string DocumentId { get; set; }

    /// <summary>
    /// <para>Example: <c>invoice</c></para>
    /// <para>One of <c>invoice</c>, <c>credit_note</c>.</para>
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    /// <summary>
    /// <para>The number that the supplier gave it.</para>
    /// <para>Example: <c>ABCD.0001</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("number")]
    public required string? Number { get; set; }

    /// <summary>
    /// <para>When we received it.</para>
    /// <para>Example: <c>2027-01-15T09:42:11.202Z</c></para>
    /// </summary>
    [JsonPropertyName("receivedAt")]
    public required DateTimeOffset ReceivedAt { get; set; }

    /// <summary>
    /// <para>When your software first got this document with an API key; null when it did not.</para>
    /// <para>Example: <c>null</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("fetchedAt")]
    public required DateTimeOffset? FetchedAt { get; set; }
}

public sealed class PeppolReceivedDocumentsResponse : ApiObject
{
    /// <summary>The documents, the last one first.</summary>
    [JsonPropertyName("data")]
    public required IList<PeppolReceivedDocumentListItem> Data { get; set; }

    /// <summary>
    /// <para>Send this as <c>cursor</c> to get the next page; null on the last page.</para>
    /// <para>Example: <c>null</c></para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("nextCursor")]
    public required string? NextCursor { get; set; }
}

public sealed class SampleInvoice : ApiObject
{
    /// <summary>Example: <c>ABCD.0001</c></summary>
    [JsonPropertyName("number")]
    public required string Number { get; set; }

    /// <summary>Example: <c>paid</c></summary>
    [JsonPropertyName("status")]
    public required string Status { get; set; }
}

public sealed class SampleInvoicesResponse : ApiObject
{
    [JsonPropertyName("data")]
    public required IList<SampleInvoice> Data { get; set; }
}

/// <summary>Every code that the documentation has. The API can add more.</summary>
public static class ApiErrorCode
{
    public const string AccountSuspended = "account_suspended";
    public const string ApiAccessRequired = "api_access_required";
    public const string AttachmentsNotSupportedOnKsef = "attachments_not_supported_on_ksef";
    public const string AttachmentsTooLarge = "attachments_too_large";
    public const string BalanceBlocked = "balance_blocked";
    public const string CompanyDetailsIncomplete = "company_details_incomplete";
    public const string CompanyNotFound = "company_not_found";
    public const string CountryNotFound = "country_not_found";
    public const string DuplicateAttachment = "duplicate_attachment";
    public const string DuplicateInvoice = "duplicate_invoice";
    public const string EnterpriseRequired = "enterprise_required";
    public const string IdempotencyKeyReused = "idempotency_key_reused";
    public const string InsufficientBalance = "insufficient_balance";
    public const string InsufficientPermission = "insufficient_permission";
    public const string InternalError = "internal_error";
    public const string InvalidApiKey = "invalid_api_key";
    public const string InvalidAttachmentFilename = "invalid_attachment_filename";
    public const string InvalidBase64File = "invalid_base64_file";
    public const string InvalidBase64Xml = "invalid_base64_xml";
    public const string InvalidCursor = "invalid_cursor";
    public const string InvalidIdempotencyKey = "invalid_idempotency_key";
    public const string InvalidJson = "invalid_json";
    public const string InvalidPdf = "invalid_pdf";
    public const string InvalidUblXml = "invalid_ubl_xml";
    public const string InvoiceHasProblems = "invoice_has_problems";
    public const string MissingRecipient = "missing_recipient";
    public const string MissingTestRecipient = "missing_test_recipient";
    public const string MultipartNotSupported = "multipart_not_supported";
    public const string NoLegalEntity = "no_legal_entity";
    public const string NoProductionLegalEntity = "no_production_legal_entity";
    public const string NotAwaitingApproval = "not_awaiting_approval";
    public const string PayloadTooLarge = "payload_too_large";
    public const string PdfEncrypted = "pdf_encrypted";
    public const string PdfTooLarge = "pdf_too_large";
    public const string PdfTooManyPages = "pdf_too_many_pages";
    public const string PeppolOwnershipRequired = "peppol_ownership_required";
    public const string PeppolRegistrationMismatch = "peppol_registration_mismatch";
    public const string PeppolSendingNotEnabled = "peppol_sending_not_enabled";
    public const string RateLimitExceeded = "rate_limit_exceeded";
    public const string ReceivedDocumentNotFound = "received_document_not_found";
    public const string SignedUblNotSupported = "signed_ubl_not_supported";
    public const string SingleXmlOnly = "single_xml_only";
    public const string SubmissionNotFound = "submission_not_found";
    public const string SubmissionNotSaved = "submission_not_saved";
    public const string SupplierMismatch = "supplier_mismatch";
    public const string TestKeyRequired = "test_key_required";
    public const string TooManyAttachments = "too_many_attachments";
    public const string TooManyOpenPdfs = "too_many_open_pdfs";
    public const string UnsupportedAttachmentType = "unsupported_attachment_type";
    public const string UnsupportedMediaType = "unsupported_media_type";
    public const string UsageInvoiceUnpaid = "usage_invoice_unpaid";
    public const string ValidationFailed = "validation_failed";
}

namespace EasyPeppol;

/// <summary>The parameters of <c>SendAndWaitAsync</c>.</summary>
public sealed class SendAndWaitParams
{
    /// <summary>The invoice or credit note, as <c>SendInvoiceAsync</c> takes it.</summary>
    public required SendInvoiceBody Body { get; set; }

    /// <summary>Your own value for this invoice, which makes it safe to call this again.</summary>
    public required string IdempotencyKey { get; set; }

    /// <summary>
    /// How long to wait at most, from the moment that the API accepted the
    /// invoice: a minute by default.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(1);
}

/// <summary>The answer of <c>SendAndWaitAsync</c>.</summary>
public sealed class SendAndWaitResponse
{
    public required SendAndWaitResponseData Data { get; set; }
}

public sealed class SendAndWaitResponseData
{
    public required string SubmissionId { get; set; }

    /// <summary>
    /// <para><c>sending</c> when the time was up before it was known.</para>
    /// <para>One of <c>sent</c>, <c>sending</c>, <c>delivered</c>, <c>failed</c>, <c>unconfirmed</c>.</para>
    /// </summary>
    public required string Status { get; set; }

    public string? ErrorMessage { get; set; }
}

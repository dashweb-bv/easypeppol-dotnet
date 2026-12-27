namespace EasyPeppol;

/// <summary>
/// <para>An error that the API answered with.</para>
/// <para><c>Message</c> says what went wrong, in English.</para>
/// </summary>
public class ApiException(string message, int status) : Exception(message)
{
    /// <summary>The HTTP status.</summary>
    public int Status { get; } = status;

    /// <summary>
    /// What went wrong. The API can add codes: go by <c>Status</c> for a new one.
    /// <see cref="ApiErrorCode"/> has the codes of the documentation.
    /// </summary>
    public string? Code { get; init; }

    /// <summary>For wrong input: what is wrong with each field.</summary>
    public IList<ApiFieldError>? Errors { get; init; }

    /// <summary>The ID of the request, for your log and for support.</summary>
    public string? RequestId { get; init; }

    /// <summary>With status 429: the number of seconds to wait.</summary>
    public int? RetryAfter { get; init; }

    /// <summary>The submission of the invoice, when the API already has one.</summary>
    public string? SubmissionId { get; set; }

    /// <summary>With <c>invoice_has_problems</c>: what is wrong in the invoice.</summary>
    public IList<PeppolPdfProblem>? Problems { get; init; }
}

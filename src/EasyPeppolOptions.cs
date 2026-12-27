namespace EasyPeppol;

/// <summary>What the client does in another way than by default.</summary>
public sealed class EasyPeppolOptions
{
    /// <summary>The address of the API, when it is another one than the default.</summary>
    public Uri BaseUrl { get; set; } = new("https://api.budgetinvoice.com");

    /// <summary>
    /// How often a request that goes over a limit is repeated, after the wait
    /// that the API asks for: 2 times by default. A wait of more than a minute
    /// gives the error at once.
    /// </summary>
    public int MaxRetries { get; set; } = 2;

    /// <summary>
    /// <para>Your own <c>HttpClient</c>, such as one with a proxy or a log.</para>
    /// <para>
    /// Its handler must not follow a redirect or repeat a request by itself, so
    /// turn off <c>AllowAutoRedirect</c>. A shorter <c>Timeout</c> of its own counts too.
    /// </para>
    /// </summary>
    public HttpClient? HttpClient { get; set; }
}

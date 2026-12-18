namespace Dax.Formatter;

/// <summary>
/// The options for a <see cref="DaxFormatterClient"/>. The client copies them when it is created, so later
/// changes to this object have no effect on it.
/// </summary>
public sealed class DaxFormatterClientOptions
{
    /// <summary>
    /// Gets or sets the name of the calling application, which the service uses for usage statistics. The default
    /// is the name of the entry assembly.
    /// </summary>
    public string? ApplicationName { get; set; }

    /// <summary>
    /// Gets or sets the version of the calling application. The default is the file version of the entry assembly.
    /// </summary>
    public string? ApplicationVersion { get; set; }

    /// <summary>
    /// Gets or sets the base address of the service. The default is <c>https://api.daxformatter.com/</c>.
    /// </summary>
    public Uri Endpoint { get; set; } = new Uri("https://api.daxformatter.com/");

    /// <summary>
    /// Gets or sets how long the client waits for the response to a single request before it retries or gives up.
    /// The default is 60 seconds. A call that needs several requests or retries can take longer.
    /// </summary>
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Gets or sets how many times the client retries a request after a transient failure. The default is 2. Set
    /// it to 0 to disable retries.
    /// </summary>
    public int MaxRetries { get; set; } = 2;

    /// <summary>
    /// Gets or sets the maximum number of concurrent requests for a single call, when the call has more texts
    /// than fit in one request. The default is 2.
    /// </summary>
    public int MaxConcurrentRequests { get; set; } = 2;
}

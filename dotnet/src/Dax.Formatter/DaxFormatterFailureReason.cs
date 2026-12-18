namespace Dax.Formatter;

/// <summary>
/// Specifies why a call to the DAX Formatter service failed.
/// </summary>
/// <remarks>
/// Future minor versions may add values. Treat any value you don't recognize as <see cref="Unknown"/>.
/// </remarks>
public enum DaxFormatterFailureReason
{
    /// <summary>
    /// The reason is unknown.
    /// </summary>
    Unknown,

    /// <summary>
    /// The service did not respond within the request timeout.
    /// </summary>
    Timeout,

    /// <summary>
    /// The request did not reach the service, or its response did not arrive.
    /// </summary>
    NetworkError,

    /// <summary>
    /// The service responded with an HTTP status code that does not indicate success.
    /// </summary>
    HttpError,

    /// <summary>
    /// The service returned a response that the client could not interpret as the results of the request.
    /// </summary>
    InvalidResponse,
}

using System.Net;

namespace Dax.Formatter.Transport;

/// <summary>
/// Decides whether a failed attempt should be retried, and how long to wait first.
/// </summary>
internal sealed class RetryPolicy
{
    private static readonly TimeSpan s_firstDelay = TimeSpan.FromSeconds(0.8);
    private static readonly TimeSpan s_longestDelay = TimeSpan.FromSeconds(60);

    private readonly int _maxRetries;
    private readonly TimeSpan _requestTimeout;

    public RetryPolicy(int maxRetries, TimeSpan requestTimeout)
    {
        _maxRetries = maxRetries;
        _requestTimeout = requestTimeout;
    }

    /// <summary>Decides whether to retry after a failed attempt, and how long to wait first.</summary>
    /// <param name="failure">The failed attempt.</param>
    /// <param name="attempt">The number of the failed attempt, starting at 1.</param>
    /// <param name="requestId">The identifier of the request, used to vary the wait between requests.</param>
    /// <param name="delay">How long to wait before the next attempt.</param>
    /// <returns><see langword="false"/> if the request should fail now instead of being retried.</returns>
    public bool TryGetDelay(AttemptResult failure, int attempt, Guid requestId, out TimeSpan delay)
    {
        delay = TimeSpan.Zero;
        if (attempt > _maxRetries || !IsTransient(failure.Reason, failure.StatusCode))
        {
            return false;
        }

        delay = GetBackoff(attempt, requestId);
        if (failure.RetryAfter is not TimeSpan retryAfter)
        {
            return true;
        }

        // A service that asks for a wait longer than a whole request is allowed to take isn't coming back soon.
        if (retryAfter > _requestTimeout)
        {
            return false;
        }

        if (retryAfter > delay)
        {
            delay = retryAfter;
        }

        return true;
    }

    public static bool IsTransient(DaxFormatterFailureReason reason, HttpStatusCode? statusCode)
    {
        if (reason is DaxFormatterFailureReason.Timeout or DaxFormatterFailureReason.NetworkError)
        {
            return true;
        }

        if (reason != DaxFormatterFailureReason.HttpError || statusCode is null)
        {
            return false;
        }

        return (int)statusCode.Value is 408 or 429 or 500 or 502 or 503 or 504;
    }

    /// <summary>Gets the wait before the next attempt.</summary>
    /// <remarks>
    /// Each wait is double the previous one, varied by up to a quarter either way so that requests that failed
    /// together don't all retry together. The variation is derived from the request id, which is random.
    /// </remarks>
    private static TimeSpan GetBackoff(int attempt, Guid requestId)
    {
        var doublings = Math.Min(attempt - 1, 16);
        var milliseconds = Math.Min(s_firstDelay.TotalMilliseconds * (1 << doublings), s_longestDelay.TotalMilliseconds);

        var bytes = requestId.ToByteArray();
        var fraction = bytes[attempt % bytes.Length] / 255.0;

        return TimeSpan.FromMilliseconds(milliseconds * (0.75 + (0.5 * fraction)));
    }
}

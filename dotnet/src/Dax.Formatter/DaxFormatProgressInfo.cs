namespace Dax.Formatter;

/// <summary>
/// Reports the progress of a call that formats several texts.
/// </summary>
public sealed class DaxFormatProgressInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatProgressInfo"/> class.
    /// </summary>
    /// <param name="completed">The number of texts formatted so far.</param>
    /// <param name="total">The total number of texts in the call.</param>
    public DaxFormatProgressInfo(int completed, int total)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(completed);
        ArgumentOutOfRangeException.ThrowIfNegative(total);

        Completed = completed;
        Total = total;
    }

    /// <summary>
    /// Gets the number of texts formatted so far.
    /// </summary>
    /// <remarks>
    /// The client reports progress values one at a time, in increasing order. However, a
    /// <see cref="Progress{T}"/> created without a <see cref="SynchronizationContext"/>, as in a console
    /// application, invokes its handler on the thread pool, where two reports can run out of order. In that case,
    /// keep the largest value received.
    /// </remarks>
    public int Completed { get; }

    /// <summary>
    /// Gets the total number of texts in the call.
    /// </summary>
    public int Total { get; }
}

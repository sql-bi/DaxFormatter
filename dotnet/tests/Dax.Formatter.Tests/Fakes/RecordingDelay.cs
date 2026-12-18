using Dax.Formatter.Transport;

namespace Dax.Formatter.Tests.Fakes;

/// <summary>
/// Records the waits between attempts instead of waiting, so tests run without delays.
/// </summary>
internal sealed class RecordingDelay : IDelay
{
    private readonly List<TimeSpan> _delays = [];

    public IReadOnlyList<TimeSpan> Delays
    {
        get
        {
            lock (_delays)
            {
                return [.. _delays];
            }
        }
    }

    /// <summary>
    /// Gets or sets an action to run when a wait starts, for example to cancel on behalf of the caller.
    /// </summary>
    public Action? OnWait { get; set; }

    public Task WaitAsync(TimeSpan delay, CancellationToken cancellationToken)
    {
        lock (_delays)
        {
            _delays.Add(delay);
        }

        OnWait?.Invoke();

        return cancellationToken.IsCancellationRequested
            ? Task.FromCanceled(cancellationToken)
            : Task.CompletedTask;
    }
}

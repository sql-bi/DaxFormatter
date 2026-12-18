namespace Dax.Formatter.Batching;

/// <summary>
/// Reports how many texts of a call are done. Requests finish on different threads, so each count is queued under
/// a lock, and one thread at a time delivers the queue to the handler outside the lock. The handler therefore gets
/// the counts one at a time and in increasing order, and a slow handler never blocks the other threads.
/// </summary>
internal sealed class ProgressReporter
{
    private readonly object _gate = new();
    private readonly Queue<int> _pending = new();
    private readonly IProgress<DaxFormatProgressInfo>? _progress;
    private readonly int _total;
    private int _completed;
    private bool _draining;

    public ProgressReporter(IProgress<DaxFormatProgressInfo>? progress, int total)
    {
        _progress = progress;
        _total = total;
    }

    public void Report(int newlyCompleted)
    {
        if (_progress is null || newlyCompleted == 0)
        {
            return;
        }

        lock (_gate)
        {
            _completed += newlyCompleted;
            _pending.Enqueue(_completed);
            if (_draining)
            {
                return;
            }

            _draining = true;
        }

        Drain(_progress);
    }

    /// <summary>Delivers the queued counts to the handler until the queue is empty.</summary>
    /// <remarks>Runs on the thread that found no other thread draining.</remarks>
    private void Drain(IProgress<DaxFormatProgressInfo> progress)
    {
        var emptied = false;
        try
        {
            while (true)
            {
                int completed;
                lock (_gate)
                {
                    if (_pending.Count == 0)
                    {
                        _draining = false;
                        emptied = true;
                        return;
                    }

                    completed = _pending.Dequeue();
                }

                progress.Report(new DaxFormatProgressInfo(completed, _total));
            }
        }
        finally
        {
            // A handler that throws fails the call. Clear the flag so that the next report can still drain.
            if (!emptied)
            {
                lock (_gate)
                {
                    _draining = false;
                }
            }
        }
    }
}

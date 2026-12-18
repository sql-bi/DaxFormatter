namespace Dax.Formatter.Transport;

/// <summary>
/// The wait between two attempts of a request. Tests replace it so that they don't actually wait.
/// </summary>
internal interface IDelay
{
    Task WaitAsync(TimeSpan delay, CancellationToken cancellationToken);
}

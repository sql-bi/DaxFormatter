namespace Dax.Formatter.Configuration;

/// <summary>
/// The most that one request to the service can carry.
/// </summary>
internal sealed class BatchLimits
{
    /// <summary>The default limits.</summary>
    /// <remarks>These are estimates: they haven't been measured against the service yet.</remarks>
    public static readonly BatchLimits Default = new(maxTexts: 250, maxCharacters: 250_000);

    public BatchLimits(int maxTexts, int maxCharacters)
    {
        MaxTexts = maxTexts;
        MaxCharacters = maxCharacters;
    }

    public int MaxTexts { get; }

    public int MaxCharacters { get; }
}

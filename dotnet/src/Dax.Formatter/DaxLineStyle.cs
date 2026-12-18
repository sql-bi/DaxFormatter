namespace Dax.Formatter;

/// <summary>
/// Specifies the line length of the formatted text.
/// </summary>
public enum DaxLineStyle
{
    /// <summary>
    /// Long lines: an expression stays on one line as long as it fits.
    /// </summary>
    LongLine,

    /// <summary>
    /// Short lines: each function argument goes on its own line.
    /// </summary>
    ShortLine,
}

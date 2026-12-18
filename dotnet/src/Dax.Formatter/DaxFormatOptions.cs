namespace Dax.Formatter;

/// <summary>
/// The options for a formatting call: the kind of text, how to format it, and the model it comes from. Every call
/// requires options, and one instance can be reused across calls.
/// </summary>
public sealed class DaxFormatOptions
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatOptions"/> class for texts of the specified kind.
    /// </summary>
    /// <param name="kind">
    /// The kind of text. Use <see cref="DaxKind.Expression"/> for any text that comes from a model, and
    /// <see cref="DaxKind.Auto"/> only for a query or for text of unknown kind.
    /// </param>
    public DaxFormatOptions(DaxKind kind)
    {
        Kind = kind;
    }

    /// <summary>
    /// Gets or sets the kind of text to format.
    /// </summary>
    public DaxKind Kind { get; set; }

    /// <summary>
    /// Gets or sets the line length style. The default is <see cref="DaxLineStyle.LongLine"/>.
    /// </summary>
    public DaxLineStyle LineStyle { get; set; }

    /// <summary>
    /// Gets or sets the spacing after function names. The default is
    /// <see cref="DaxSpacingStyle.SpaceAfterFunction"/>.
    /// </summary>
    public DaxSpacingStyle SpacingStyle { get; set; }

    /// <summary>
    /// Gets or sets the list and decimal separators used in the texts. The default is
    /// <see cref="DaxSeparatorStyle.CommaAndPoint"/>.
    /// </summary>
    public DaxSeparatorStyle SeparatorStyle { get; set; }

    /// <summary>
    /// Gets or sets information about the model the texts come from. It doesn't affect formatting: the service
    /// uses it for anonymous usage statistics, which help SQLBI improve DAX Formatter.
    /// </summary>
    public DaxModelInfo? ModelInfo { get; set; }
}

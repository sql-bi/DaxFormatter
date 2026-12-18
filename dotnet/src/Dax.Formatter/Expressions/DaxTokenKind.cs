namespace Dax.Formatter.Expressions;

/// <summary>
/// The kinds of token that <see cref="DaxTextScanner"/> tells apart.
/// </summary>
internal enum DaxTokenKind
{
    /// <summary>The end of the text.</summary>
    End,

    /// <summary>A line feed outside strings, names and comments.</summary>
    LineBreak,

    /// <summary>A <c>//</c> or <c>--</c> comment, without the line feed that ends it.</summary>
    LineComment,

    /// <summary>A <c>/* */</c> comment, which can span lines.</summary>
    BlockComment,

    /// <summary>A string in double quotes, which can span lines.</summary>
    String,

    /// <summary>A table name in single quotes.</summary>
    QuotedName,

    /// <summary>A column or measure name in square brackets.</summary>
    BracketName,

    /// <summary>Any other single character.</summary>
    Other,
}

namespace Dax.Formatter.Expressions;

/// <summary>
/// The line the client writes above the DAX of a model object. Such DAX has no name of its own, and the header
/// makes the service read it as a definition. <see cref="HeaderRemover"/> strips it from the formatted text.
/// </summary>
internal sealed class ExpressionHeader
{
    /// <summary>The header for any expression that isn't a function body.</summary>
    public static readonly ExpressionHeader Measure = new("[x] :=", indentsBody: false);

    /// <summary>The header for the body of a user-defined function.</summary>
    public static readonly ExpressionHeader Function = new("FUNCTION x =", indentsBody: true);

    private ExpressionHeader(string text, bool indentsBody)
    {
        Text = text;
        IndentsBody = indentsBody;
    }

    public string Text { get; }

    /// <summary>Gets a value indicating whether the service indents the lines below this header.</summary>
    public bool IndentsBody { get; }

    public static ExpressionHeader For(string text)
    {
        return FunctionBodyRecognizer.IsFunctionBody(text) ? Function : Measure;
    }

    /// <summary>Puts the header above a text.</summary>
    /// <remarks>The header gets a line of its own, so the lines of the text keep their column positions.</remarks>
    public string AddTo(string text)
    {
        return string.Concat(Text, "\n", text);
    }
}

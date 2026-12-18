namespace Dax.Formatter.Expressions;

/// <summary>
/// Tells the body of a user-defined function apart from any other expression. After any white space and comments,
/// a function body starts with a parameter list in balanced parentheses followed by <c>=&gt;</c>, an arrow that
/// DAX uses only in function definitions.
/// </summary>
internal static class FunctionBodyRecognizer
{
    public static bool IsFunctionBody(string text)
    {
        var scanner = new DaxTextScanner(text, 0);
        if (!ReadSignificant(scanner, '('))
        {
            return false;
        }

        // A parameter's default value can contain nested parentheses, strings and names.
        var depth = 1;
        while (depth > 0)
        {
            var kind = scanner.Read();
            if (kind == DaxTokenKind.End)
            {
                return false;
            }

            if (kind == DaxTokenKind.Other && scanner.TokenCharacter == '(')
            {
                depth++;
            }
            else if (kind == DaxTokenKind.Other && scanner.TokenCharacter == ')')
            {
                depth--;
            }
        }

        if (!ReadSignificant(scanner, '='))
        {
            return false;
        }

        return scanner.Read() == DaxTokenKind.Other && scanner.TokenCharacter == '>';
    }

    /// <summary>
    /// Skips white space, line breaks and comments, then checks whether the next character is the expected one.
    /// </summary>
    private static bool ReadSignificant(DaxTextScanner scanner, char expected)
    {
        while (true)
        {
            var kind = scanner.Read();
            if (kind is DaxTokenKind.LineBreak or DaxTokenKind.LineComment or DaxTokenKind.BlockComment)
            {
                continue;
            }

            if (kind != DaxTokenKind.Other)
            {
                return false;
            }

            if (!char.IsWhiteSpace(scanner.TokenCharacter))
            {
                return scanner.TokenCharacter == expected;
            }
        }
    }
}

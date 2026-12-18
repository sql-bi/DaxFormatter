namespace Dax.Formatter.Expressions;

/// <summary>
/// Converts the position of a syntax error, which the service reports for the text it received, into a position
/// in the text the caller passed in.
/// </summary>
internal static class ErrorLocator
{
    private const int TabStop = 8;

    /// <summary>Converts a position reported by the service into a position in the caller's text.</summary>
    /// <returns>The zero-based line and the UTF-16 index within that line.</returns>
    public static (int Line, int Column) Locate(string originalText, bool hasHeader, int line, int column)
    {
        var targetLine = Math.Max(line, 0);
        if (hasHeader)
        {
            // The header isn't part of the caller's text, so an error on it can only point to the start.
            if (targetLine == 0)
            {
                return (0, 0);
            }

            targetLine--;
        }

        var currentLine = 0;
        var lineStart = 0;
        while (currentLine < targetLine)
        {
            var lineFeed = originalText.IndexOf('\n', lineStart);
            if (lineFeed < 0)
            {
                break;
            }

            lineStart = lineFeed + 1;
            currentLine++;
        }

        var lineEnd = FindLineEnd(originalText, lineStart);
        if (currentLine < targetLine)
        {
            // The service reports an error at the end of the input on the line after the last one.
            return (currentLine, lineEnd - lineStart);
        }

        return (currentLine, ToIndex(originalText, lineStart, lineEnd, Math.Max(column, 0)) - lineStart);
    }

    /// <summary>Finds the end of a line, excluding its line feed and any carriage return before it.</summary>
    private static int FindLineEnd(string text, int lineStart)
    {
        var lineFeed = text.IndexOf('\n', lineStart);
        var end = lineFeed < 0 ? text.Length : lineFeed;
        if (end > lineStart && text[end - 1] == '\r')
        {
            end--;
        }

        return end;
    }

    /// <summary>Converts a column reported by the service into an index in the text.</summary>
    /// <remarks>
    /// The service counts a tab as a jump to the next tab stop and gives a carriage return no width.
    /// </remarks>
    private static int ToIndex(string text, int lineStart, int lineEnd, int targetColumn)
    {
        var column = 0;
        for (var index = lineStart; index < lineEnd; index++)
        {
            var character = text[index];
            if (character == '\r')
            {
                continue;
            }

            if (column >= targetColumn)
            {
                return index;
            }

            column = character == '\t' ? ((column / TabStop) + 1) * TabStop : column + 1;
        }

        return lineEnd;
    }
}

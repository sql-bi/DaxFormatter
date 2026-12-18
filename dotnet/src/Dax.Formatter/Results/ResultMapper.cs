using System.Diagnostics.CodeAnalysis;
using Dax.Formatter.Expressions;
using Dax.Formatter.Wire;

namespace Dax.Formatter.Results;

/// <summary>
/// Builds the result for one text from the caller's original text and the service's answer for it.
/// </summary>
internal static class ResultMapper
{
    /// <summary>Maps the service's answer for a text to its result.</summary>
    /// <returns>
    /// <see langword="false"/> if the formatted text doesn't start with the header the client added.
    /// </returns>
    public static bool TryMap(
        string originalText,
        ExpressionHeader? header,
        FormatResponseItem item,
        [NotNullWhen(true)] out DaxFormatResult? result)
    {
        // When there are errors, the service has no formatted text to return, so the field is ignored.
        if (item.Errors is { Count: > 0 } errors)
        {
            result = DaxFormatResult.Failure(originalText, MapErrors(originalText, header, errors));
            return true;
        }

        var formatted = item.Formatted ?? string.Empty;
        if (header is not null)
        {
            if (!HeaderRemover.TryRemove(formatted, header, out var body))
            {
                result = null;
                return false;
            }

            formatted = body;
        }

        // Only the final line break is removed. The others stay as the service wrote them: converting them
        // would also change the line breaks inside strings and comments, which come back exactly as sent.
        result = DaxFormatResult.Success(originalText, RemoveFinalLineBreak(formatted));
        return true;
    }

    private static List<DaxSyntaxError> MapErrors(
        string originalText,
        ExpressionHeader? header,
        List<FormatResponseError?> errors)
    {
        var mapped = new List<DaxSyntaxError>(errors.Count);
        foreach (var error in errors)
        {
            var reportedLine = error?.Line ?? 0;
            var reportedColumn = error?.Column ?? 0;
            var (line, column) = ErrorLocator.Locate(originalText, header is not null, reportedLine, reportedColumn);
            mapped.Add(new DaxSyntaxError(line, column, error?.Message ?? string.Empty));
        }

        return mapped;
    }

    private static string RemoveFinalLineBreak(string text)
    {
        if (text.Length == 0 || text[text.Length - 1] != '\n')
        {
            return text;
        }

        var end = text.Length - 1;
        if (end > 0 && text[end - 1] == '\r')
        {
            end--;
        }

        return text.Substring(0, end);
    }
}

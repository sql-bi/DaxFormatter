using System.Net;
using System.Text.Json;
using Dax.Formatter.Wire;

namespace Dax.Formatter.Transport;

/// <summary>
/// Reads the response to a request and checks that it has one result for each text sent.
/// </summary>
internal static class ResponseReader
{
    public static async Task<AttemptResult> ReadAsync(
        HttpResponseMessage response,
        int expectedCount,
        CancellationToken cancellationToken)
    {
        var status = (int)response.StatusCode;
        if (!response.IsSuccessStatusCode)
        {
            var detail = FormattableString.Invariant($"the service answered {status} ({response.ReasonPhrase})");
            return AttemptResult.Rejected(DaxFormatterFailureReason.HttpError, detail, response);
        }

        // The service answers 204 to a request with no texts, which the client never sends.
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return Invalid("the service answered 204 without results", response);
        }

        var content = await ReadContentAsync(response, cancellationToken).ConfigureAwait(false);

        List<FormatResponseItem?>? items;
        try
        {
            items = Parse(content);
        }
        catch (JsonException exception)
        {
            return Invalid("the response is not the JSON that the service documents", response, exception);
        }

        if (items is null)
        {
            return Invalid("the response has no results", response);
        }

        if (items.Count != expectedCount)
        {
            var detail = FormattableString.Invariant(
                $"the response has {items.Count} results for {expectedCount} texts");
            return Invalid(detail, response);
        }

        if (items.Contains(null))
        {
            return Invalid("the response has an empty result", response);
        }

        return AttemptResult.Success(items!, response);
    }

    private static AttemptResult Invalid(string detail, HttpResponseMessage response, Exception? error = null)
    {
        return AttemptResult.Rejected(DaxFormatterFailureReason.InvalidResponse, detail, response, error);
    }

    private static List<FormatResponseItem?>? Parse(byte[] content)
    {
        // A byte order mark isn't valid JSON, but something between the client and the service might add one.
        ReadOnlySpan<byte> byteOrderMark = [0xEF, 0xBB, 0xBF];
        var json = content.AsSpan();
        if (json.StartsWith(byteOrderMark))
        {
            json = json.Slice(byteOrderMark.Length);
        }

        return JsonSerializer.Deserialize(json, WireJsonContext.Default.ListFormatResponseItem);
    }

    private static Task<byte[]> ReadContentAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
#if NET
        return response.Content.ReadAsByteArrayAsync(cancellationToken);
#else
        cancellationToken.ThrowIfCancellationRequested();

        // Before .NET 5, Content can be null if a caller-supplied handler builds the response that way.
        if (response.Content is null)
        {
            return Task.FromResult(Array.Empty<byte>());
        }

        // The content is already buffered, so this read completes at once even though it can't be canceled.
        return response.Content.ReadAsByteArrayAsync();
#endif
    }
}

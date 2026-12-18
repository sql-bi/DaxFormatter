using System.Net;

namespace Dax.Formatter.Transport;

/// <summary>
/// One request to the service: its body, which every attempt resends, the identifiers it is sent with, and the
/// texts of the call it carries.
/// </summary>
internal sealed class FormatRequest
{
    public FormatRequest(byte[] body, IReadOnlyList<int> textIndexes, Guid operationId)
    {
        Body = body;
        TextIndexes = textIndexes;
        OperationId = operationId;
        RequestId = Guid.NewGuid();
    }

    public byte[] Body { get; }

    public int TextCount => TextIndexes.Count;

    /// <summary>Gets the indexes of the request's texts in the call's list of texts, in order.</summary>
    public IReadOnlyList<int> TextIndexes { get; }

    /// <summary>Gets the identifier of the call, shared by all its requests.</summary>
    public Guid OperationId { get; }

    /// <summary>Gets the identifier of the request, shared by all its attempts.</summary>
    public Guid RequestId { get; }

    public DaxFormatterException CreateException(
        DaxFormatterFailureReason reason,
        string detail,
        HttpStatusCode? statusCode,
        string? serviceRequestId,
        Exception? innerException)
    {
        var first = TextIndexes[0];
        var last = TextIndexes[TextIndexes.Count - 1];
        var texts = first == last
            ? FormattableString.Invariant($"the text at index {first}")
            : FormattableString.Invariant($"the texts at indexes {first} to {last}");
        var message = $"The DAX Formatter request for {texts} failed: {detail}.";

        return new DaxFormatterException(
            message,
            reason,
            statusCode,
            RequestId.ToString(),
            serviceRequestId,
            OperationId.ToString(),
            TextIndexes,
            innerException);
    }
}

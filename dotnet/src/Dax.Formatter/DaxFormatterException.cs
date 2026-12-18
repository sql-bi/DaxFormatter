using System.Net;

namespace Dax.Formatter;

/// <summary>
/// The exception that is thrown when a call to the DAX Formatter service fails. A syntax error in a DAX text is
/// not a failure: it is reported in the <see cref="DaxFormatResult"/> for that text.
/// </summary>
public sealed class DaxFormatterException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatterException"/> class.
    /// </summary>
    public DaxFormatterException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatterException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public DaxFormatterException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatterException"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public DaxFormatterException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatterException"/> class with the full details of the
    /// failure. The client uses this constructor. It is public so that applications can create the exception in
    /// their own tests.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="reason">The reason the call failed.</param>
    /// <param name="statusCode">The HTTP status code of the response, if one was received.</param>
    /// <param name="requestId">The identifier the client assigned to the request.</param>
    /// <param name="serviceRequestId">The identifier the service assigned to the request.</param>
    /// <param name="operationId">The identifier the client assigned to the call.</param>
    /// <param name="textIndexes">
    /// The indexes, within the texts of the call, of the texts in the failed request. The collection is copied.
    /// </param>
    /// <param name="innerException">The exception that caused the failure, if any.</param>
    public DaxFormatterException(
        string message,
        DaxFormatterFailureReason reason,
        HttpStatusCode? statusCode,
        string? requestId,
        string? serviceRequestId,
        string? operationId,
        IEnumerable<int>? textIndexes,
        Exception? innerException)
        : base(message, innerException)
    {
        Reason = reason;
        StatusCode = statusCode;
        RequestId = requestId;
        ServiceRequestId = serviceRequestId;
        OperationId = operationId;
        if (textIndexes is not null)
        {
            TextIndexes = [.. textIndexes];
        }
    }

    /// <summary>
    /// Gets the reason the call failed.
    /// </summary>
    public DaxFormatterFailureReason Reason { get; }

    /// <summary>
    /// Gets the HTTP status code of the response, or <see langword="null"/> if no response was received.
    /// </summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>
    /// Gets the identifier the client assigned to the failed request and sent in the
    /// <c>DaxFormatter-Request-Id</c> header. It is set even if no response was received.
    /// </summary>
    public string? RequestId { get; }

    /// <summary>
    /// Gets the identifier the service assigned to the failed request, taken from the <c>x-azure-ref</c> response
    /// header, or <see langword="null"/> if no response was received.
    /// </summary>
    public string? ServiceRequestId { get; }

    /// <summary>
    /// Gets the identifier the client assigned to the call and sent in the <c>DaxFormatter-Operation-Id</c> header
    /// of each of its requests, or <see langword="null"/> if the exception wasn't created by the client.
    /// </summary>
    public string? OperationId { get; }

    /// <summary>
    /// Gets the indexes, within the texts of the call, of the texts in the failed request, in order. The list is
    /// empty if they aren't known. Blank texts are never sent, so they are never included.
    /// </summary>
    public IReadOnlyList<int> TextIndexes { get; } = [];
}

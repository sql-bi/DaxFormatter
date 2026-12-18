namespace Dax.Formatter.Wire;

/// <summary>
/// The result for one text in the JSON body of a response. The service may omit any field or set it to null.
/// </summary>
internal sealed class FormatResponseItem
{
    public string? Formatted { get; set; }

    public List<FormatResponseError?>? Errors { get; set; }
}

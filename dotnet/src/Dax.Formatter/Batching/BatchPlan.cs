using Dax.Formatter.Expressions;

namespace Dax.Formatter.Batching;

/// <summary>
/// The plan for sending the texts of a call: each text's header, the requests the texts are split into, and the
/// blank texts, which aren't sent.
/// </summary>
internal sealed class BatchPlan
{
    private readonly string[] _texts;
    private readonly ExpressionHeader?[]? _headers;

    public BatchPlan(string[] texts, ExpressionHeader?[]? headers, List<Chunk> chunks, List<int> blankIndexes)
    {
        _texts = texts;
        _headers = headers;
        Chunks = chunks;
        BlankIndexes = blankIndexes;
    }

    public int TextCount => _texts.Length;

    public List<Chunk> Chunks { get; }

    public List<int> BlankIndexes { get; }

    public string GetText(int index)
    {
        return _texts[index];
    }

    /// <summary>Gets the header a text is sent under.</summary>
    /// <returns>The header, or <see langword="null"/> if the text is sent as is.</returns>
    public ExpressionHeader? GetHeader(int index)
    {
        return _headers?[index];
    }

    /// <summary>Gets the texts of a request as they are sent, each under its header.</summary>
    /// <remarks>
    /// Headers are added only when a request is written, so a large call never holds a second copy of every text.
    /// </remarks>
    public List<string> GetTextsToSend(Chunk chunk)
    {
        var dax = new List<string>(chunk.Count);
        for (var position = 0; position < chunk.Count; position++)
        {
            var index = chunk[position];
            var text = _texts[index];
            var header = GetHeader(index);
            dax.Add(header is null ? text : header.AddTo(text));
        }

        return dax;
    }
}

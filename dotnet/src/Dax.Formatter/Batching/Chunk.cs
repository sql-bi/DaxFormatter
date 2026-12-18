namespace Dax.Formatter.Batching;

/// <summary>
/// The texts that go in one request, as their indexes in the call's list of texts, in order.
/// </summary>
internal sealed class Chunk
{
    private readonly int[] _textIndexes;

    public Chunk(int[] textIndexes)
    {
        _textIndexes = textIndexes;
    }

    public int Count => _textIndexes.Length;

    public IReadOnlyList<int> TextIndexes => _textIndexes;

    public int this[int position] => _textIndexes[position];
}

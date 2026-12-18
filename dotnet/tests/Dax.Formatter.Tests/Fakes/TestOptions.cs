namespace Dax.Formatter.Tests.Fakes;

/// <summary>
/// Options for tests that aren't about options: every call has to pass some.
/// </summary>
internal static class TestOptions
{
    public static DaxFormatOptions Auto => new(DaxKind.Auto);

    public static DaxFormatOptions Expression => new(DaxKind.Expression);
}

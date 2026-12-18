using Xunit;

namespace Dax.Formatter.Tests;

public class DaxFormatOptionsTests
{
    [Theory]
    [InlineData(DaxKind.Auto)]
    [InlineData(DaxKind.Expression)]
    public void Constructor_Kind_SetsItAndLeavesTheDefaultsOfTheRest(DaxKind kind)
    {
        var options = new DaxFormatOptions(kind);

        Assert.Equal(kind, options.Kind);
        Assert.Equal(
            (DaxLineStyle.LongLine, DaxSpacingStyle.SpaceAfterFunction, DaxSeparatorStyle.CommaAndPoint),
            (options.LineStyle, options.SpacingStyle, options.SeparatorStyle));
        Assert.Null(options.ModelInfo);
    }
}

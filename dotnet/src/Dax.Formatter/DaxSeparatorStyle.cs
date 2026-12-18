namespace Dax.Formatter;

/// <summary>
/// Specifies the list separator and the decimal separator used in the DAX text. The formatted text keeps them.
/// </summary>
public enum DaxSeparatorStyle
{
    /// <summary>
    /// A comma between arguments and a point as the decimal separator: <c>DIVIDE ( 1.5, 2 )</c>.
    /// </summary>
    CommaAndPoint,

    /// <summary>
    /// A semicolon between arguments and a comma as the decimal separator: <c>DIVIDE ( 1,5; 2 )</c>.
    /// </summary>
    SemicolonAndComma,
}

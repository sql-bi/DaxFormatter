namespace Dax.Formatter;

/// <summary>
/// Specifies the mode of the Analysis Services server, for <see cref="DaxModelInfo.ServerMode"/>. The members
/// have the same names and values as <c>Microsoft.AnalysisServices.ServerMode</c>.
/// </summary>
public enum DaxServerMode
{
    /// <summary>Multidimensional mode.</summary>
    Multidimensional,

    /// <summary>SharePoint integration mode.</summary>
    SharePoint,

    /// <summary>Tabular mode.</summary>
    Tabular,

    /// <summary>The server's default mode.</summary>
    Default,
}

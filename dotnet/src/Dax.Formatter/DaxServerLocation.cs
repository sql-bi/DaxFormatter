namespace Dax.Formatter;

/// <summary>
/// Specifies where the server runs, for <see cref="DaxModelInfo.ServerLocation"/>. The members have the same
/// names and values as <c>Microsoft.AnalysisServices.ServerLocation</c>.
/// </summary>
public enum DaxServerLocation
{
    /// <summary>An on-premises server.</summary>
    OnPremise,

    /// <summary>A server in Azure.</summary>
    Azure,
}

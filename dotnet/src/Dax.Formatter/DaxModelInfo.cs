namespace Dax.Formatter;

/// <summary>
/// Describes the model the DAX texts come from, for the service's anonymous usage statistics. Every property is
/// optional. None of them affects formatting or can make a call fail: a value outside its enumeration is not sent.
/// </summary>
public sealed class DaxModelInfo
{
    /// <summary>
    /// Gets or sets the server name. The client sends only its SHA-256 hash, never the name itself.
    /// </summary>
    public string? ServerName { get; set; }

    /// <summary>
    /// Gets or sets the database name. The client sends only its SHA-256 hash, never the name itself.
    /// </summary>
    public string? DatabaseName { get; set; }

    /// <summary>
    /// Gets or sets the type of server.
    /// </summary>
    public DaxServerType? ServerType { get; set; }

    /// <summary>
    /// Gets or sets the mode of the Analysis Services server. A
    /// <c>Microsoft.AnalysisServices.ServerMode</c> value can be cast to this type.
    /// </summary>
    public DaxServerMode? ServerMode { get; set; }

    /// <summary>
    /// Gets or sets the edition of the Analysis Services server. A
    /// <c>Microsoft.AnalysisServices.ServerEdition</c> value can be cast to this type.
    /// </summary>
    public DaxServerEdition? ServerEdition { get; set; }

    /// <summary>
    /// Gets or sets where the server runs. A <c>Microsoft.AnalysisServices.ServerLocation</c> value can be cast
    /// to this type.
    /// </summary>
    public DaxServerLocation? ServerLocation { get; set; }

    /// <summary>
    /// Gets or sets the server version, such as <c>16.0.143.21</c>.
    /// </summary>
    public string? ServerVersion { get; set; }

    /// <summary>
    /// Gets or sets the compatibility level of the database, such as <c>1600</c>.
    /// </summary>
    public int? CompatibilityLevel { get; set; }
}

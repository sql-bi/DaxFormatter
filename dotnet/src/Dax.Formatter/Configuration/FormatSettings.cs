using System.Globalization;
using Dax.Formatter.Wire;

namespace Dax.Formatter.Configuration;

/// <summary>
/// A validated, immutable copy of a <see cref="DaxFormatOptions"/>, with its values converted to what the service
/// expects. Server and database names are kept only as hashes.
/// </summary>
internal sealed class FormatSettings
{
    private const string NotDefined = " is not a value of its enumeration.";

    private FormatSettings(DaxFormatOptions options)
    {
        Kind = options.Kind switch
        {
            DaxKind.Auto or DaxKind.Expression => options.Kind,
            _ => throw new ArgumentException(nameof(options.Kind) + NotDefined, nameof(options)),
        };

        MaxLineLength = options.LineStyle switch
        {
            DaxLineStyle.LongLine => 0,
            DaxLineStyle.ShortLine => 1,
            _ => throw new ArgumentException(nameof(options.LineStyle) + NotDefined, nameof(options)),
        };

        SkipSpaceAfterFunctionName = options.SpacingStyle switch
        {
            DaxSpacingStyle.SpaceAfterFunction => false,
            DaxSpacingStyle.NoSpaceAfterFunction => true,
            _ => throw new ArgumentException(nameof(options.SpacingStyle) + NotDefined, nameof(options)),
        };

        (ListSeparator, DecimalSeparator) = options.SeparatorStyle switch
        {
            DaxSeparatorStyle.CommaAndPoint => (",", "."),
            DaxSeparatorStyle.SemicolonAndComma => (";", ","),
            _ => throw new ArgumentException(nameof(options.SeparatorStyle) + NotDefined, nameof(options)),
        };

        var model = options.ModelInfo;
        if (model is null)
        {
            return;
        }

        ServerNameHash = model.ServerName is null ? null : NameHash.Compute(model.ServerName);
        DatabaseNameHash = model.DatabaseName is null ? null : NameHash.Compute(model.DatabaseName);

        // Model info only feeds usage statistics, so it must never fail a call. A value outside its enumeration,
        // such as one that a later version of Analysis Services adds, is left out.
        ServerType = model.ServerType switch
        {
            DaxServerType.AnalysisServices => "SSAS",
            DaxServerType.PowerBIDesktop => "PBI Desktop",
            DaxServerType.PowerBIReportServer => "PBI Report Server",
            DaxServerType.PowerPivot => "PowerPivot",
            DaxServerType.Ssdt => "SSDT",
            DaxServerType.AzureAnalysisServices => "AzureAS",
            DaxServerType.PowerBIService => "PBI Service",
            DaxServerType.Offline => "Offline",
            _ => null,
        };

        // For these, the service expects the member name, which matches the name in Analysis Services.
        ServerMode = NameIfDefined(model.ServerMode);
        ServerEdition = NameIfDefined(model.ServerEdition);
        ServerLocation = NameIfDefined(model.ServerLocation);
        ServerVersion = model.ServerVersion;
        DatabaseCompatibilityLevel = model.CompatibilityLevel?.ToString(CultureInfo.InvariantCulture);
    }

    public DaxKind Kind { get; }

    public int MaxLineLength { get; }

    public bool SkipSpaceAfterFunctionName { get; }

    public string ListSeparator { get; }

    public string DecimalSeparator { get; }

    public string? ServerNameHash { get; }

    public string? DatabaseNameHash { get; }

    public string? ServerType { get; }

    public string? ServerMode { get; }

    public string? ServerEdition { get; }

    public string? ServerLocation { get; }

    public string? ServerVersion { get; }

    public string? DatabaseCompatibilityLevel { get; }

    public static FormatSettings From(DaxFormatOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        return new FormatSettings(options);
    }

    private static string? NameIfDefined<TEnum>(TEnum? value)
        where TEnum : struct, Enum
    {
        if (value is not TEnum known)
        {
            return null;
        }

#if NET
        return Enum.IsDefined(known) ? known.ToString() : null;
#else
        return Enum.IsDefined(typeof(TEnum), known) ? known.ToString() : null;
#endif
    }
}

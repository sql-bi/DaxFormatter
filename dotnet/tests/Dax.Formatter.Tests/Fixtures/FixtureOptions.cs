using System.Text.Json;

namespace Dax.Formatter.Tests.Fixtures;

/// <summary>
/// Reads the options of a fixture case, which use names shared by every client language.
/// </summary>
internal static class FixtureOptions
{
    public static DaxFormatOptions Read(JsonElement options)
    {
        var result = new DaxFormatOptions(ReadKind(options))
        {
            LineStyle = ReadEnum<DaxLineStyle>(options, "lineStyle"),
            SpacingStyle = ReadEnum<DaxSpacingStyle>(options, "spacingStyle"),
            SeparatorStyle = ReadEnum<DaxSeparatorStyle>(options, "separatorStyle"),
        };

        if (options.TryGetProperty("modelInfo", out var model))
        {
            result.ModelInfo = new DaxModelInfo
            {
                ServerName = ReadString(model, "serverName"),
                DatabaseName = ReadString(model, "databaseName"),
                ServerType = ReadOptionalEnum<DaxServerType>(model, "serverType"),
                ServerMode = ReadOptionalEnum<DaxServerMode>(model, "serverMode"),
                ServerEdition = ReadOptionalEnum<DaxServerEdition>(model, "serverEdition"),
                ServerLocation = ReadOptionalEnum<DaxServerLocation>(model, "serverLocation"),
                ServerVersion = ReadString(model, "serverVersion"),
                CompatibilityLevel = model.TryGetProperty("compatibilityLevel", out var level) ? level.GetInt32() : null,
            };
        }

        return result;
    }

    /// <summary>Reads the kind of a fixture case.</summary>
    /// <remarks>The kind has no default, so a fixture that omits it is invalid.</remarks>
    public static DaxKind ReadKind(JsonElement element)
    {
        return ReadOptionalEnum<DaxKind>(element, "kind")
            ?? throw new InvalidOperationException("The fixture has no kind.");
    }

    private static TEnum ReadEnum<TEnum>(JsonElement element, string name)
        where TEnum : struct, Enum
    {
        return ReadOptionalEnum<TEnum>(element, name) ?? default;
    }

    private static TEnum? ReadOptionalEnum<TEnum>(JsonElement element, string name)
        where TEnum : struct, Enum
    {
        var value = ReadString(element, name);
        if (value is null)
        {
            return null;
        }

        return Enum.TryParse<TEnum>(value, ignoreCase: true, out var result)
            ? result
            : throw new InvalidOperationException("The fixture has the unknown value '" + value + "'.");
    }

    private static string? ReadString(JsonElement element, string name)
    {
        return element.TryGetProperty(name, out var value) ? value.GetString() : null;
    }
}

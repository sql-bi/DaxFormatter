# Dax.Formatter [![CI](https://github.com/sql-bi/DaxFormatter/actions/workflows/dotnet-ci.yml/badge.svg)](https://github.com/sql-bi/DaxFormatter/actions/workflows/dotnet-ci.yml)

`Dax.Formatter` is the .NET client for [DAX Formatter](https://www.daxformatter.com), the SQLBI service that formats DAX code and reports its syntax errors.

## Install

```bash
dotnet add package Dax.Formatter
```

The package targets .NET Standard 2.0 and .NET 10.

## Format a query

```csharp
var client = new DaxFormatterClient();
var options = new DaxFormatOptions(DaxKind.Auto);

DaxFormatResult result = await client.FormatAsync("EVALUATE Customer ORDER BY Customer[Name]", options);

Console.WriteLine(result.FormattedText);
```

`DaxKind.Auto` lets the service work out what the text is. Use it for a query, or for text of unknown kind.

The client is thread-safe: create one and reuse it.

## Format the measures of a model

Use `DaxKind.Expression` for any DAX that comes from a model. Pass your objects and a function that returns the DAX of each one. Each result carries its object in `Item`.

```csharp
var options = new DaxFormatOptions(DaxKind.Expression);

var results = await client.FormatBatchAsync(model.Measures, measure => measure.Expression, options);

foreach (var result in results)
{
    if (result.Succeeded)
    {
        result.Item.Expression = result.FormattedText;
    }
}
```

A single call can format thousands of texts, and the results come back in the same order as the input.

## Format objects of different types

Build one list with the DAX of each object and a function that writes the result back. A single call formats them all.

```csharp
var items = new List<(string Dax, Action<string> Update)>();

foreach (var measure in model.Measures)
    items.Add((measure.Expression, dax => measure.Expression = dax));

foreach (var column in model.CalculatedColumns)
    items.Add((column.Expression, dax => column.Expression = dax));

foreach (var function in model.Functions)
    items.Add((function.Expression, dax => function.Expression = dax));

foreach (var filter in model.RoleFilters)
    items.Add((filter.Expression, dax => filter.Expression = dax));

var options = new DaxFormatOptions(DaxKind.Expression);
var results = await client.FormatBatchAsync(items, item => item.Dax, options);

foreach (var result in results)
{
    if (result.Succeeded)
    {
        result.Item.Update(result.FormattedText);
    }
}
```

## Handle errors

A syntax error doesn't throw. The result has `Succeeded` set to `false`, and `Errors` lists each error with its message and its zero-based line and column.

A service or network failure throws `DaxFormatterException`, after the client has retried the request.

```csharp
try
{
    var result = await client.FormatAsync(text, options);

    if (result.Succeeded)
    {
        Console.WriteLine(result.FormattedText);
    }
    else
    {
        foreach (var error in result.Errors)
        {
            Console.WriteLine($"Line {error.Line + 1}, column {error.Column + 1}: {error.Message}");
        }
    }
}
catch (DaxFormatterException ex)
{
    Console.WriteLine($"The request failed ({ex.Reason}): {ex.Message}");
}
```

## Formatting options

```csharp
var options = new DaxFormatOptions(DaxKind.Expression)
{
    LineStyle = DaxLineStyle.ShortLine,
    SpacingStyle = DaxSpacingStyle.NoSpaceAfterFunction,
    SeparatorStyle = DaxSeparatorStyle.SemicolonAndComma,
};
```

- `LineStyle`: `LongLine` (default) keeps an expression on one line as long as it fits. `ShortLine` puts each argument on its own line.
- `SpacingStyle`: `SpaceAfterFunction` (default) writes `SUM ( x )`. `NoSpaceAfterFunction` writes `SUM( x )`.
- `SeparatorStyle`: `CommaAndPoint` (default) is for `DIVIDE ( 1.5, 2 )`. `SemicolonAndComma` is for `DIVIDE ( 1,5; 2 )`.

## Describe your model

Add `ModelInfo` to the options to describe the model your DAX comes from. It doesn't change the formatting. The data is anonymized and helps SQLBI understand how DAX Formatter is used and improve it.

```csharp
var options = new DaxFormatOptions(DaxKind.Expression)
{
    ModelInfo = new DaxModelInfo
    {
        ServerName = "MyServer",
        DatabaseName = "Contoso",
        ServerType = DaxServerType.AnalysisServices,
        ServerMode = DaxServerMode.Tabular,
        ServerEdition = DaxServerEdition.Enterprise64,
        ServerLocation = DaxServerLocation.OnPremise,
        ServerVersion = "16.0.143.21",
        CompatibilityLevel = 1600,
    },
};
```

- `ServerName` and `DatabaseName` are sent only as SHA-256 hashes, never as names.
- `ServerMode`, `ServerEdition` and `ServerLocation` match the TOM enums, so you can cast a TOM value: `(DaxServerEdition)server.Edition`.

## Feedback

Report bugs and request features in [GitHub Issues](https://github.com/sql-bi/DaxFormatter/issues).

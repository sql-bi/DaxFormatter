namespace Dax.Formatter;

/// <summary>
/// Specifies the kind of DAX text being formatted, which determines how the client sends it to the service.
/// </summary>
/// <remarks>
/// Use <see cref="Expression"/> for any text that comes from a model, and <see cref="Auto"/> only for a query or
/// for text of unknown kind. There is no default, because an expression sent as <see cref="Auto"/> can be
/// formatted incorrectly, without any error, if it starts with a comparison such as
/// <c>Customer[Country] = "Italy"</c>.
/// </remarks>
public enum DaxKind
{
    /// <summary>
    /// The text is sent as is, and the service determines what it is: a query, such as <c>EVALUATE Sales</c>, or
    /// a definition that includes its name, such as <c>[Margin] := [Sales] - [Cost]</c>. Don't use this value for
    /// the DAX of a model object, which the service can mistake for a definition. Use <see cref="Expression"/>
    /// instead.
    /// </summary>
    Auto,

    /// <summary>
    /// The text is the DAX of a single model object, without its name: a measure, a calculated column, a
    /// calculated table, a role filter, a calculation item, or the body of a user-defined function.
    /// </summary>
    Expression,
}

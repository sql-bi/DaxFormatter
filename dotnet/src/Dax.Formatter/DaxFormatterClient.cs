using Dax.Formatter.Batching;
using Dax.Formatter.Configuration;
using Dax.Formatter.Transport;

namespace Dax.Formatter;

/// <summary>
/// Formats DAX text by calling the DAX Formatter service. Instances are thread-safe and intended to be reused:
/// create one and keep it for the lifetime of the application.
/// </summary>
/// <remarks>
/// A syntax error in a text is reported in its <see cref="DaxFormatResult"/>. A service or network failure throws
/// <see cref="DaxFormatterException"/>, and cancellation by the caller throws
/// <see cref="OperationCanceledException"/>.
/// </remarks>
public class DaxFormatterClient
{
    private readonly Lazy<BatchFormatter> _formatter;

    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatterClient"/> class with the default options. The
    /// client uses a shared <see cref="HttpClient"/>.
    /// </summary>
    public DaxFormatterClient()
        : this(new DaxFormatterClientOptions())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatterClient"/> class with the specified options. The
    /// client uses a shared <see cref="HttpClient"/>.
    /// </summary>
    /// <param name="options">The client options, which are copied.</param>
    public DaxFormatterClient(DaxFormatterClientOptions options)
        : this(httpClient: null, ClientSettings.From(options), TaskDelay.Instance, BatchLimits.Default)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatterClient"/> class that sends its requests through
    /// the specified <see cref="HttpClient"/>.
    /// </summary>
    /// <remarks>
    /// This is the only constructor that takes an <see cref="HttpClient"/>, which lets
    /// <c>services.AddHttpClient&lt;DaxFormatterClient&gt;()</c> create the client. The container supplies the
    /// options if they are registered.
    /// </remarks>
    /// <param name="httpClient">
    /// The <see cref="HttpClient"/> to use. The caller owns it: the client never modifies or disposes it, and
    /// ignores its <see cref="HttpClient.BaseAddress"/>.
    /// </param>
    /// <param name="options">
    /// The client options, which are copied, or <see langword="null"/> to use the defaults.
    /// </param>
    public DaxFormatterClient(HttpClient httpClient, DaxFormatterClientOptions? options = null)
        : this(httpClient, options ?? new DaxFormatterClientOptions(), TaskDelay.Instance, BatchLimits.Default)
    {
    }

    internal DaxFormatterClient(
        HttpClient httpClient,
        DaxFormatterClientOptions options,
        IDelay delay,
        BatchLimits limits)
        : this(Required(httpClient), ClientSettings.From(options), delay, limits)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DaxFormatterClient"/> class without creating its formatter.
    /// </summary>
    /// <remarks>
    /// Nothing is created or resolved here, so a derived class such as a mock costs nothing to construct. A failed
    /// creation isn't cached: the next call tries again. Two concurrent first calls may each create a formatter;
    /// it holds no resources, and only one is kept.
    /// </remarks>
    private DaxFormatterClient(HttpClient? httpClient, ClientSettings settings, IDelay delay, BatchLimits limits)
    {
        _formatter = new Lazy<BatchFormatter>(
            () => BatchFormatter.Create(httpClient ?? SharedHttpClient.Instance, settings, delay, limits),
            LazyThreadSafetyMode.PublicationOnly);
    }

    /// <summary>
    /// Formats a single DAX text.
    /// </summary>
    /// <param name="text">
    /// The DAX text. A blank text returns an empty formatted text without calling the service.
    /// </param>
    /// <param name="options">The options for the call, including the kind of text.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The formatted text, or the syntax errors found in the text.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> or <paramref name="options"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException"><paramref name="options"/> contains a value that is not valid.</exception>
    /// <exception cref="DaxFormatterException">The service or the network failed.</exception>
    /// <exception cref="OperationCanceledException">The call was canceled.</exception>
    public virtual Task<DaxFormatResult> FormatAsync(
        string text,
        DaxFormatOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);
        var settings = FormatSettings.From(options);

        return FormatOneAsync(text, settings, cancellationToken);
    }

    /// <summary>
    /// Formats several DAX texts in as few requests as possible and returns one result per text, in the same
    /// order as the texts.
    /// </summary>
    /// <param name="texts">The DAX texts. They are enumerated once, before the first request.</param>
    /// <param name="options">The options for the call, including the kind of text.</param>
    /// <param name="progress">
    /// An object that receives the number of texts formatted so far, or <see langword="null"/>.
    /// </param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>One result per text, or an empty list if there are no texts.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="texts"/> or <paramref name="options"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// A text is <see langword="null"/>, or <paramref name="options"/> contains a value that is not valid.
    /// </exception>
    /// <exception cref="DaxFormatterException">The service or the network failed. No results are returned.</exception>
    /// <exception cref="OperationCanceledException">The call was canceled.</exception>
    public virtual Task<IReadOnlyList<DaxFormatResult>> FormatBatchAsync(
        IEnumerable<string> texts,
        DaxFormatOptions options,
        IProgress<DaxFormatProgressInfo>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(texts);
        ArgumentNullException.ThrowIfNull(options);

        string[] copy = [.. texts];
        var missing = Array.IndexOf(copy, null);
        if (missing >= 0)
        {
            var message = FormattableString.Invariant($"The text at index {missing} is null.");
            throw new ArgumentException(message, nameof(texts));
        }

        var settings = FormatSettings.From(options);

        return FormatManyAsync(copy, settings, progress, cancellationToken);
    }

    /// <summary>
    /// Formats the DAX text of several items, such as the measures of a model, and returns one result per item,
    /// in the same order as the items. Each result includes its item.
    /// </summary>
    /// <typeparam name="TItem">The type of the items.</typeparam>
    /// <param name="items">The items. They are enumerated once, before the first request.</param>
    /// <param name="textSelector">A function that returns the DAX text of an item.</param>
    /// <param name="options">The options for the call, including the kind of text.</param>
    /// <param name="progress">
    /// An object that receives the number of texts formatted so far, or <see langword="null"/>.
    /// </param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>One result per item, or an empty list if there are no items.</returns>
    /// <remarks>
    /// This method calls
    /// <see cref="FormatBatchAsync(IEnumerable{string}, DaxFormatOptions, IProgress{DaxFormatProgressInfo}?, CancellationToken)"/>,
    /// so overriding that method also changes the behavior of this one.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="items"/>, <paramref name="textSelector"/> or <paramref name="options"/> is
    /// <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="textSelector"/> returned <see langword="null"/>, or <paramref name="options"/> contains a
    /// value that is not valid.
    /// </exception>
    /// <exception cref="DaxFormatterException">The service or the network failed. No results are returned.</exception>
    /// <exception cref="OperationCanceledException">The call was canceled.</exception>
    public Task<IReadOnlyList<DaxFormatResult<TItem>>> FormatBatchAsync<TItem>(
        IEnumerable<TItem> items,
        Func<TItem, string> textSelector,
        DaxFormatOptions options,
        IProgress<DaxFormatProgressInfo>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(textSelector);
        ArgumentNullException.ThrowIfNull(options);

        TItem[] copy = [.. items];
        var texts = new string[copy.Length];
        for (var index = 0; index < copy.Length; index++)
        {
            var text = textSelector(copy[index]);
            if (text is null)
            {
                var message = FormattableString.Invariant(
                    $"The text selector returned null for the item at index {index}.");
                throw new ArgumentException(message, nameof(textSelector));
            }

            texts[index] = text;
        }

        // Call the string overload now rather than after an await, so that invalid options also throw synchronously.
        var formatting = FormatBatchAsync(texts, options, progress, cancellationToken);

        return PairAsync(copy, formatting);
    }

    private static HttpClient Required(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        return httpClient;
    }

    private async Task<DaxFormatResult> FormatOneAsync(
        string text,
        FormatSettings settings,
        CancellationToken cancellationToken)
    {
        var results = await _formatter.Value
            .FormatAsync([text], settings, progress: null, cancellationToken)
            .ConfigureAwait(false);

        return results[0];
    }

    private async Task<IReadOnlyList<DaxFormatResult>> FormatManyAsync(
        string[] texts,
        FormatSettings settings,
        IProgress<DaxFormatProgressInfo>? progress,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (texts.Length == 0)
        {
            return [];
        }

        return await _formatter.Value
            .FormatAsync(texts, settings, progress, cancellationToken)
            .ConfigureAwait(false);
    }

    private static async Task<IReadOnlyList<DaxFormatResult<TItem>>> PairAsync<TItem>(
        TItem[] items,
        Task<IReadOnlyList<DaxFormatResult>> formatting)
    {
        var results = await formatting.ConfigureAwait(false);
        if (results is null || results.Count != items.Length)
        {
            throw new InvalidOperationException("FormatBatchAsync must return one result for each text.");
        }

        var paired = new DaxFormatResult<TItem>[items.Length];
        for (var index = 0; index < items.Length; index++)
        {
            paired[index] = new DaxFormatResult<TItem>(items[index], results[index]);
        }

        return paired;
    }
}

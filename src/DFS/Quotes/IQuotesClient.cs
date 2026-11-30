namespace DFS;

public partial interface IQuotesClient
{
    /// <summary>
    /// Returns a list of your quotes.
    /// </summary>
    WithRawResponseTask<ListAllQuotesResponse> ListAsync(
        ListQuotesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a new quote with an open status.
    /// </summary>
    WithRawResponseTask<Quote> CreateAsync(
        CreateQuoteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the details of an existing quote with the given `quote_id`.
    /// </summary>
    WithRawResponseTask<Quote> RetrieveAsync(
        RetrieveQuotesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates an existing quote with the given `quote_id` by setting the values of the request body passed. Any properties not provided will be left unchanged.
    /// </summary>
    WithRawResponseTask<Quote> UpdateAsync(
        UpdateQuoteRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Cancels a quote with the given `quote_id` and sets the status to `CANCELED`. Once canceled, the quote link is no longer available.
    /// </summary>
    WithRawResponseTask<Quote> CancelAsync(
        CancelQuotesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

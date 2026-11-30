namespace DFS;

public partial interface IReturnsClient
{
    /// <summary>
    /// Creates an order return request for full, partial, or combined refunds and returns processing details for each requested return.
    ///
    /// Use the **Examples** dropdown in the **Try It!** panel to select a request body:
    ///
    ///
    ///
    ///   | Example           | Description                                                                                         |
    ///   |-------------------|-----------------------------------------------------------------------------------------------------|
    ///   | **Full return**   | Submits a full refund for the specified order, returning 100% of its value without item‑level details. |
    ///   | **Partial return**| Issues a partial refund for the specified order, refunding only the listed items and amounts.       |
    ///   | **Combined return**| Mixes modes: one order is fully refunded, while another gets a partial refund on specified items.  |
    /// </summary>
    WithRawResponseTask<PostReturnsResponse> CreateAsync(
        PostReturnsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the details of one or more returns.
    /// </summary>
    WithRawResponseTask<GetReturnsResponse> RetrieveAsync(
        RetrieveReturnsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

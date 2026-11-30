using DFS;

namespace DFS.Subscriptions;

public partial interface ICotermClient
{
    /// <summary>
    /// Creates a new co-term group for eligible subscriptions under the same account.
    /// </summary>
    WithRawResponseTask<CoTermCreateResponse> CreateAsync(
        CreateCoTermGroupRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves details for a specific co-term group using its ID.
    /// </summary>
    WithRawResponseTask<CoTermDetailResponse> RetrieveAsync(
        RetrieveCotermRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Add or remove subscriptions from an existing co-term group.
    ///
    /// Use the `action` parameter to specify "ADD" or "REMOVE".
    /// </summary>
    WithRawResponseTask<CoTermUpdateResponse> UpdateAsync(
        UpdateCoTermGroupRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Dissolves the co-term group.
    ///
    /// Subscriptions are ungrouped and their status is set to "Opted Out". This does not cancel the subscriptions, only the grouping.
    /// </summary>
    WithRawResponseTask<CoTermDeleteResponse> DeleteAsync(
        DeleteCotermRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Calculates proration, tax, and next charge amounts for a co-term group without executing the changes.
    /// </summary>
    WithRawResponseTask<CoTermEstimateResponse> EstimateAsync(
        EstimateCotermRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Finalizes the co-term group and applies billing changes.
    ///
    /// This operation generates an Order ID and returns the new aligned billing period dates for the group.
    /// </summary>
    WithRawResponseTask<CoTermExecutionResponse> ExecuteAsync(
        ExecuteCotermRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

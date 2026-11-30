using DFS;

namespace DFS.Subscriptions.CancelSurvey;

public partial interface IResponseClient
{
    /// <summary>
    /// Creates or updates a cancel survey for a subscription.
    ///
    /// Either `reasonId` or `reasonName` can be provided, but `reasonId` takes precedence.
    /// </summary>
    WithRawResponseTask<CreateResponseResponse> CreateAsync(
        CreateResponseRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a paginated list of cancel survey responses submitted within a specific date range.
    ///
    /// Results can be filtered by `startDate`, `endDate`, and optionally by `productPath`.
    ///
    /// Supports sorting by `creationTime` or `reasonId`, in ascending or descending order.
    /// </summary>
    WithRawResponseTask<QueryResponseResponse> QueryAsync(
        QueryResponseRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

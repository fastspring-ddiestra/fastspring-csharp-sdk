using DFS;
using DFS.Subscriptions.CancelSurvey;
using OneOf;

namespace DFS.Subscriptions;

public partial interface ICancelSurveyClient
{
    public IResponseClient Response { get; }

    /// <summary>
    /// Retrieves the cancel survey state for a specific `subscriptionId`.
    /// - If the subscription is **active**, returns the full list of cancel reasons for display.
    ///
    /// - If the subscription is **already canceled**, returns the selected reason, feedback, and language used during cancellation.
    /// </summary>
    WithRawResponseTask<
        OneOf<CancelSurveyReasonsResponse, CancelSurveyRecordedResponse>
    > RetrieveAsync(
        RetrieveCancelSurveyRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

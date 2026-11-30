using DFS;
using DFS.Data.V1;
using OneOf;

namespace DFS.Data;

public partial interface IV1Client
{
    public IJobsClient Jobs { get; }
    public IUtilClient Util { get; }
    public IDownloadsClient Downloads { get; }

    /// <summary>
    /// Generates a subscription report.
    ///
    /// You can apply filters on date range, country name, product name, and product path. For each filtered variable, you can define the columns you want to include in your report and how to group results.
    /// </summary>
    WithRawResponseTask<
        OneOf<PostSubscriptionSyncResponse, PostSubscriptionAsyncResponse>
    > GenerateSubscriptionReportAsync(
        GenerateSubscriptionReportRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generates a revenue report.
    ///
    /// You can apply filters on date range, country name, product name, and product path. For each filtered variable, you can define the columns you want to include in your report and how to group results.
    /// </summary>
    WithRawResponseTask<
        OneOf<PostRevenueSyncResponse, PostRevenueAsyncResponse>
    > GenerateRevenueReportAsync(
        GenerateRevenueReportRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

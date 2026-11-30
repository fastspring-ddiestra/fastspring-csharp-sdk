using DFS;

namespace DFS.Data.V1;

public partial interface IDownloadsClient
{
    /// <summary>
    /// Downloads a report with the given `job_id`.
    /// </summary>
    WithRawResponseTask<string> RetrieveAsync(
        RetrieveDownloadsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

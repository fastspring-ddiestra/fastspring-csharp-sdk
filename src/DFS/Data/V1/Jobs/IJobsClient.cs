using DFS;

namespace DFS.Data.V1;

public partial interface IJobsClient
{
    /// <summary>
    /// Returns a list of all jobs and their status.
    /// </summary>
    WithRawResponseTask<IEnumerable<GetJobsResponseItem>> ListAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the details of an existing job with the given `job_id`.
    /// </summary>
    WithRawResponseTask<GetJobIdResponse> RetrieveAsync(
        RetrieveJobsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

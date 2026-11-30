using DFS;

namespace DFS.Data.V1;

public partial interface IUtilClient
{
    /// <summary>
    /// Resets the cache for data service endpoints.
    /// </summary>
    WithRawResponseTask<string> ResetCacheAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

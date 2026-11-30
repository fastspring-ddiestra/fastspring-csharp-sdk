namespace DFS;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class NotFoundError(object body, DFS.RawResponse? rawResponse = null)
    : DFSApiException("NotFoundError", 404, body, rawResponse: rawResponse);

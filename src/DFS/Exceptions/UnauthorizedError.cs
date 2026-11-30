namespace DFS;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class UnauthorizedError(object body, DFS.RawResponse? rawResponse = null)
    : DFSApiException("UnauthorizedError", 401, body, rawResponse: rawResponse);

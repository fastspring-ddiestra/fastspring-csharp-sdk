namespace DFS;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class InternalServerError(object body, DFS.RawResponse? rawResponse = null)
    : DFSApiException("InternalServerError", 500, body, rawResponse: rawResponse);

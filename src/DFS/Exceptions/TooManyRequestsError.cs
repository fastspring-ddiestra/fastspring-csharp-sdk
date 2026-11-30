namespace DFS;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class TooManyRequestsError(object body, DFS.RawResponse? rawResponse = null)
    : DFSApiException("TooManyRequestsError", 429, body, rawResponse: rawResponse);

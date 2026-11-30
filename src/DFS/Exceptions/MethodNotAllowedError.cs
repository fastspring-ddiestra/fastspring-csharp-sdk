namespace DFS;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class MethodNotAllowedError(Proforma405Response body, DFS.RawResponse? rawResponse = null)
    : DFSApiException("MethodNotAllowedError", 405, body, rawResponse: rawResponse)
{
    /// <summary>
    /// The body of the response that triggered the exception.
    /// </summary>
    public new Proforma405Response Body => body;
}

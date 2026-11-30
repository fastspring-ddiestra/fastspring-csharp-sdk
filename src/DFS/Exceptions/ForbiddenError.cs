namespace DFS;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class ForbiddenError(AuthFailureResponse body, DFS.RawResponse? rawResponse = null)
    : DFSApiException("ForbiddenError", 403, body, rawResponse: rawResponse)
{
    /// <summary>
    /// The body of the response that triggered the exception.
    /// </summary>
    public new AuthFailureResponse Body => body;
}

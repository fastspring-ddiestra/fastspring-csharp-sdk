using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Data.V1;

[Serializable]
public record RetrieveDownloadsRequest
{
    /// <summary>
    /// A unique identifier for the job.
    /// </summary>
    [JsonIgnore]
    public required string JobId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

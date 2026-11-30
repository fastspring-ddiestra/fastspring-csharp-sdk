using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record RetrieveReturnsRequest
{
    /// <summary>
    /// Unique identifier to reference a specific return.
    /// </summary>
    [JsonIgnore]
    public required string ReturnId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

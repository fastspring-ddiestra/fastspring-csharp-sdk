using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[Serializable]
public record RetrieveCotermRequest
{
    /// <summary>
    /// Unique identifier for the co-term group.
    /// </summary>
    [JsonIgnore]
    public required string CotermGroupId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record PostReturnsRequest
{
    [JsonPropertyName("returns")]
    public IEnumerable<PostReturnsRequestReturnsItem> Returns { get; set; } =
        new List<PostReturnsRequestReturnsItem>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

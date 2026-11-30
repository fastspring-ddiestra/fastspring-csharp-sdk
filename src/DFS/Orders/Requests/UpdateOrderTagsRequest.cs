using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record UpdateOrderTagsRequest
{
    [JsonPropertyName("orders")]
    public IEnumerable<UpdateOrderTagsRequestOrdersItem> Orders { get; set; } =
        new List<UpdateOrderTagsRequestOrdersItem>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

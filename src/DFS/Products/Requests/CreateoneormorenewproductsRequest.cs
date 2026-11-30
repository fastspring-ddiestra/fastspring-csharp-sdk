using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record CreateoneormorenewproductsRequest
{
    [JsonPropertyName("products")]
    public IEnumerable<CreateoneormorenewproductsRequestProductsItem> Products { get; set; } =
        new List<CreateoneormorenewproductsRequestProductsItem>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

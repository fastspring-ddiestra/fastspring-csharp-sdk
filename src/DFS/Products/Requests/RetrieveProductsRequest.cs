using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record RetrieveProductsRequest
{
    /// <summary>
    /// Unique identifier to reference a specific product, also known as the product path ID.
    /// </summary>
    [JsonIgnore]
    public required string ProductPath { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

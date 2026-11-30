using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Products;

[Serializable]
public record RetrieveOffersRequest
{
    /// <summary>
    /// Unique identifier to reference a specific product, also known as the product path ID.
    /// </summary>
    [JsonIgnore]
    public required string ProductPath { get; set; }

    /// <summary>
    /// A specific type of offer available for the product.
    /// </summary>
    [JsonIgnore]
    public RetrieveOffersRequestType? Type { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

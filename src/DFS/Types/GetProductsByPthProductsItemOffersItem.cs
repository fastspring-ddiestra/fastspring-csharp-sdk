using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record GetProductsByPthProductsItemOffersItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// A specific type of offer available for the product.
    /// </summary>
    [JsonPropertyName("type")]
    public GetProductsByPthProductsItemOffersItemType? Type { get; set; }

    [JsonPropertyName("display")]
    public GetProductsByPthProductsItemOffersItemDisplay? Display { get; set; }

    /// <summary>
    /// List of product items included in the offer.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<string>? Items { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

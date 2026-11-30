using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record CreateoneormorenewproductsRequestProductsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The product path ID.
    /// </summary>
    [JsonPropertyName("product")]
    public required string Product { get; set; }

    /// <summary>
    /// Display information for the product in different languages.
    /// </summary>
    [JsonPropertyName("display")]
    public required CreateoneormorenewproductsRequestProductsItemDisplay Display { get; set; }

    /// <summary>
    /// Pricing details for the product.
    /// </summary>
    [JsonPropertyName("pricing")]
    public required CreateoneormorenewproductsRequestProductsItemPricing Pricing { get; set; }

    /// <summary>
    /// A term used to highlight the product's special status or importance, such as its ranking or recognition (e.g., "Best Value", "Editor's Choice").
    /// </summary>
    [JsonPropertyName("badge")]
    public CreateoneormorenewproductsRequestProductsItemBadge? Badge { get; set; }

    /// <summary>
    /// The rank or position of the product in a display or list, representing its relative importance or display priority.
    /// </summary>
    [JsonPropertyName("rank")]
    public int? Rank { get; set; }

    [JsonPropertyName("description")]
    public CreateoneormorenewproductsRequestProductsItemDescription? Description { get; set; }

    [JsonPropertyName("fulfillment")]
    public CreateoneormorenewproductsRequestProductsItemFulfillment? Fulfillment { get; set; }

    /// <summary>
    /// URL to the product image, which will be displayed on the product page.
    /// </summary>
    [JsonPropertyName("image")]
    public string? Image { get; set; }

    /// <summary>
    /// The format of the product.
    /// </summary>
    [JsonPropertyName("format")]
    public CreateoneormorenewproductsRequestProductsItemFormat? Format { get; set; }

    /// <summary>
    /// Stock Keeping Unit, a unique identifier for the product in the inventory system.
    /// </summary>
    [JsonPropertyName("sku")]
    public string? Sku { get; set; }

    /// <summary>
    /// Additional custom attributes for the product, represented as key-value pairs.
    /// </summary>
    [JsonPropertyName("attributes")]
    public CreateoneormorenewproductsRequestProductsItemAttributes? Attributes { get; set; }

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

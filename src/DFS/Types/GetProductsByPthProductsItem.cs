using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record GetProductsByPthProductsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The product path ID.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// The parent product, if applicable.
    /// </summary>
    [JsonPropertyName("parent")]
    public string? Parent { get; set; }

    /// <summary>
    /// Unique reference ID for the product in the app.
    /// </summary>
    [JsonPropertyName("productAppReference")]
    public string? ProductAppReference { get; set; }

    /// <summary>
    /// Display information for the product in different languages.
    /// </summary>
    [JsonPropertyName("display")]
    public GetProductsByPthProductsItemDisplay? Display { get; set; }

    /// <summary>
    /// Description details for the product.
    /// </summary>
    [JsonPropertyName("description")]
    public GetProductsByPthProductsItemDescription? Description { get; set; }

    /// <summary>
    /// URL to the product image.
    /// </summary>
    [JsonPropertyName("image")]
    public string? Image { get; set; }

    /// <summary>
    /// Stock Keeping Unit, a unique identifier for the product in the inventory system.
    /// </summary>
    [JsonPropertyName("sku")]
    public string? Sku { get; set; }

    /// <summary>
    /// Product badge label for display (e.g., Popular, Best Value)
    /// </summary>
    [JsonPropertyName("badge")]
    public string? Badge { get; set; }

    /// <summary>
    /// Sort rank for product ordering within a group
    /// </summary>
    [JsonPropertyName("rank")]
    public int? Rank { get; set; }

    /// <summary>
    /// Custom key-value attributes
    /// </summary>
    [JsonPropertyName("attributes")]
    public Dictionary<string, string>? Attributes { get; set; }

    /// <summary>
    /// Quantity-based discount tiers. Keys are quantity thresholds.
    /// </summary>
    [JsonPropertyName("quantityDiscounts")]
    public Dictionary<string, double?>? QuantityDiscounts { get; set; }

    /// <summary>
    /// Indicates whether a product is shown in the public catalog (public) or hidden from buyers (private).
    /// </summary>
    [JsonPropertyName("visibility")]
    public GetProductsByPthProductsItemVisibility? Visibility { get; set; }

    /// <summary>
    /// Indicates whether this product can be included in seller-generated quotes (true) or not (false).
    /// </summary>
    [JsonPropertyName("quotable")]
    public bool? Quotable { get; set; }

    /// <summary>
    /// List of offers associated with the product.
    /// </summary>
    [JsonPropertyName("offers")]
    public IEnumerable<GetProductsByPthProductsItemOffersItem>? Offers { get; set; }

    /// <summary>
    /// Details of fulfillment for the offer.
    /// </summary>
    [JsonPropertyName("fulfillments")]
    public GetProductsByPthProductsItemFulfillments? Fulfillments { get; set; }

    /// <summary>
    /// The format of the product.
    /// </summary>
    [JsonPropertyName("format")]
    public GetProductsByPthProductsItemFormat? Format { get; set; }

    /// <summary>
    /// Tax code for the product.
    /// </summary>
    [JsonPropertyName("taxcode")]
    public string? Taxcode { get; set; }

    /// <summary>
    /// A description of the tax code.
    /// </summary>
    [JsonPropertyName("taxcodeDescription")]
    public string? TaxcodeDescription { get; set; }

    /// <summary>
    /// Pricing details for the product.
    /// </summary>
    [JsonPropertyName("pricing")]
    public GetProductsByPthProductsItemPricing? Pricing { get; set; }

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

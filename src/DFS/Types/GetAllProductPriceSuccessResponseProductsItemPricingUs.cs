using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;

namespace DFS;

/// <summary>
/// Pricing details for the US region.
/// </summary>
[Serializable]
public record GetAllProductPriceSuccessResponseProductsItemPricingUs : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The currency used for the price.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// The price of the product.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// The price display format.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// Discounts applied based on quantity, keys are numeric strings.
    /// </summary>
    [JsonPropertyName("quantityDiscount")]
    public Dictionary<string, DiscountAppliedToProduct>? QuantityDiscount { get; set; }

    /// <summary>
    /// Reason for the discount, keyed by language code (for example `{"en": "Seasonal Promotion"}`). When the product has no discount, the API returns the literal string `"null"` instead of an object.
    /// </summary>
    [JsonPropertyName("discountReason")]
    public OneOf<Dictionary<string, string>, string>? DiscountReason { get; set; }

    /// <summary>
    /// The number of periods the discount is valid for. When the product has no discount, the API returns the literal string `"null"` instead of a number.
    /// </summary>
    [JsonPropertyName("discountPeriodCount")]
    public OneOf<int, string>? DiscountPeriodCount { get; set; }

    /// <summary>
    /// Availability period for the pricing.
    /// </summary>
    [JsonPropertyName("available")]
    public GetAllProductPriceSuccessResponseProductsItemPricingUsAvailable? Available { get; set; }

    /// <summary>
    /// The setup fee for the product.
    /// </summary>
    [JsonPropertyName("setupFeePrice")]
    public double? SetupFeePrice { get; set; }

    /// <summary>
    /// The display format for the setup fee.
    /// </summary>
    [JsonPropertyName("setupFeePriceDisplay")]
    public string? SetupFeePriceDisplay { get; set; }

    /// <summary>
    /// Reason for the setup fee.
    /// </summary>
    [JsonPropertyName("setupFeeReason")]
    public GetAllProductPriceSuccessResponseProductsItemPricingUsSetupFeeReason? SetupFeeReason { get; set; }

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

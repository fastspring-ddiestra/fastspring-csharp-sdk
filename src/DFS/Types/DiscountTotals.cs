using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Summary of discount totals.
/// </summary>
[Serializable]
public record DiscountTotals : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Total product-level discounts.
    /// </summary>
    [JsonPropertyName("productLevelDiscountTotal")]
    public double? ProductLevelDiscountTotal { get; set; }

    /// <summary>
    /// Formatted total product-level discounts.
    /// </summary>
    [JsonPropertyName("productLevelDiscountTotalDisplay")]
    public string? ProductLevelDiscountTotalDisplay { get; set; }

    /// <summary>
    /// Total coupon-level discounts.
    /// </summary>
    [JsonPropertyName("couponLevelDiscountTotal")]
    public double? CouponLevelDiscountTotal { get; set; }

    /// <summary>
    /// Formatted total coupon-level discounts.
    /// </summary>
    [JsonPropertyName("couponLevelDiscountTotalDisplay")]
    public string? CouponLevelDiscountTotalDisplay { get; set; }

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

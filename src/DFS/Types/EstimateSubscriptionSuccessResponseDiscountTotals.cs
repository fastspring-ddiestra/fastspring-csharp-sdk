using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Discount amounts broken down by type.
/// </summary>
[Serializable]
public record EstimateSubscriptionSuccessResponseDiscountTotals : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Total discount from product-level pricing rules.
    /// </summary>
    [JsonPropertyName("productLevelDiscountTotal")]
    public float? ProductLevelDiscountTotal { get; set; }

    /// <summary>
    /// Human-readable product-level discount total.
    /// </summary>
    [JsonPropertyName("productLevelDiscountTotalDisplay")]
    public string? ProductLevelDiscountTotalDisplay { get; set; }

    /// <summary>
    /// Total discount from applied coupon codes.
    /// </summary>
    [JsonPropertyName("couponLevelDiscountTotal")]
    public float? CouponLevelDiscountTotal { get; set; }

    /// <summary>
    /// Human-readable coupon-level discount total.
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

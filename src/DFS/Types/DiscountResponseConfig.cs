using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record DiscountResponseConfig : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Discount type. **(Beta)** Must be `flat` when `orderLevelDiscount` is `true`.
    /// </summary>
    [JsonPropertyName("type")]
    public DiscountConfigType? Type { get; set; }

    /// <summary>
    /// Percentage amount to discount. Required when `type` is `percent`. Decimal values are accepted.
    /// </summary>
    [JsonPropertyName("percent")]
    public double? Percent { get; set; }

    /// <summary>
    /// Per-currency flat discount amounts. Required when `type` is `flat`. All values must be greater than `0`.
    /// </summary>
    [JsonPropertyName("amount")]
    public DiscountConfigAmount? Amount { get; set; }

    /// <summary>
    /// Indicates whether this coupon uses a multi-tier discount configuration.
    /// </summary>
    [JsonPropertyName("hasMultipleDiscounts")]
    public bool? HasMultipleDiscounts { get; set; }

    /// <summary>
    /// Array of multi-tier discount configurations. Populated only when `hasMultipleDiscounts` is `true`.
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<MultiDiscountTier>? Discounts { get; set; }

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

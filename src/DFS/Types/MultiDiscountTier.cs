using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// A single discount tier within a multi-tier configuration.
/// </summary>
[Serializable]
public record MultiDiscountTier : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Discount type for this tier.
    /// </summary>
    [JsonPropertyName("type")]
    public MultiDiscountTierType? Type { get; set; }

    /// <summary>
    /// Percentage amount for this tier. Required when `type` is `percent`. Decimal values are accepted.
    /// </summary>
    [JsonPropertyName("percent")]
    public double? Percent { get; set; }

    /// <summary>
    /// Per-currency flat discount amounts for this tier. Required when `type` is `flat`.
    /// </summary>
    [JsonPropertyName("amount")]
    public MultiDiscountTierAmount? Amount { get; set; }

    /// <summary>
    /// Product path identifiers this tier applies to. Omit to apply this tier to all products. At most one tier per coupon may omit this field.
    /// </summary>
    [JsonPropertyName("products")]
    public IEnumerable<string>? Products { get; set; }

    /// <summary>
    /// Number of billing periods this tier's discount applies to.
    /// </summary>
    [JsonPropertyName("discountPeriodCount")]
    public int? DiscountPeriodCount { get; set; }

    /// <summary>
    /// Applies this tier's discount starting in the first billing period rather than the next renewal period.
    /// </summary>
    [JsonPropertyName("applyDiscountImmediately")]
    public bool? ApplyDiscountImmediately { get; set; }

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

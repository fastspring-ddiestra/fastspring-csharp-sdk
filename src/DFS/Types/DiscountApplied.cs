using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Discount applied to a subscription.
/// </summary>
[Serializable]
public record DiscountApplied : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Type of discount (e.g., "VOLUME_PERCENT_OFF").
    /// </summary>
    [JsonPropertyName("discountType")]
    public string? DiscountType { get; set; }

    /// <summary>
    /// How long (in intervals) this discount is valid.
    /// </summary>
    [JsonPropertyName("discountDuration")]
    public int? DiscountDuration { get; set; }

    /// <summary>
    /// Path or identifier for this discount.
    /// </summary>
    [JsonPropertyName("discountPath")]
    public string? DiscountPath { get; set; }

    /// <summary>
    /// Discount amount per unit in base currency.
    /// </summary>
    [JsonPropertyName("discountUnitAmount")]
    public double? DiscountUnitAmount { get; set; }

    /// <summary>
    /// Discount percentage applied.
    /// </summary>
    [JsonPropertyName("discountPercent")]
    public double? DiscountPercent { get; set; }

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

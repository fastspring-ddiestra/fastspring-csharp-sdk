using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Discount applied to a subscription, note: it is a bit different from DiscountApplied.
/// </summary>
[Serializable]
public record DiscountAddOn : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Indicates if the discount is applied immediately.
    /// </summary>
    [JsonPropertyName("applyDiscountImmediately")]
    public bool? ApplyDiscountImmediately { get; set; }

    /// <summary>
    /// Path to the discount source, either product path or coupon code.
    /// </summary>
    [JsonPropertyName("discountPath")]
    public string? DiscountPath { get; set; }

    /// <summary>
    /// Duration of the discount in billing periods. Null if indefinite.
    /// </summary>
    [JsonPropertyName("discountDuration")]
    public string? DiscountDuration { get; set; }

    /// <summary>
    /// Percentage value of the discount.
    /// </summary>
    [JsonPropertyName("percentValue")]
    public float? PercentValue { get; set; }

    /// <summary>
    /// Fixed amount discount value.
    /// </summary>
    [JsonPropertyName("discountValue")]
    public float? DiscountValue { get; set; }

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

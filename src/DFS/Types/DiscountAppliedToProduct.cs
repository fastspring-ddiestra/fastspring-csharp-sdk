using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Discount applied for buying 5 items.
/// </summary>
[Serializable]
public record DiscountAppliedToProduct : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The discount percentage.
    /// </summary>
    [JsonPropertyName("discountPercent")]
    public double? DiscountPercent { get; set; }

    /// <summary>
    /// The discount value.
    /// </summary>
    [JsonPropertyName("discountValue")]
    public double? DiscountValue { get; set; }

    /// <summary>
    /// The display format for the discount.
    /// </summary>
    [JsonPropertyName("discountValueDisplay")]
    public string? DiscountValueDisplay { get; set; }

    /// <summary>
    /// The price per unit after the discount.
    /// </summary>
    [JsonPropertyName("unitPrice")]
    public double? UnitPrice { get; set; }

    /// <summary>
    /// The display format for the unit price.
    /// </summary>
    [JsonPropertyName("unitPriceDisplay")]
    public string? UnitPriceDisplay { get; set; }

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

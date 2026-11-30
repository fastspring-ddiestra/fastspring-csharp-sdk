using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Applied tax details for the item.
/// </summary>
[Serializable]
public record TaxDetail : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Jurisdiction used to determine the rate (e.g., country or state).
    /// </summary>
    [JsonPropertyName("jurisdiction")]
    public string? Jurisdiction { get; set; }

    /// <summary>
    /// Tax category code used when calculating the rule.
    /// </summary>
    [JsonPropertyName("taxCode")]
    public string? TaxCode { get; set; }

    /// <summary>
    /// Type of tax applied.
    /// </summary>
    [JsonPropertyName("taxType")]
    public string? TaxType { get; set; }

    /// <summary>
    /// Decimal tax rate applied.
    /// </summary>
    [JsonPropertyName("taxRate")]
    public double? TaxRate { get; set; }

    /// <summary>
    /// Percentage tax rate applied.
    /// </summary>
    [JsonPropertyName("taxPercent")]
    public double? TaxPercent { get; set; }

    /// <summary>
    /// Calculated tax amount.
    /// </summary>
    [JsonPropertyName("taxPrice")]
    public double? TaxPrice { get; set; }

    /// <summary>
    /// Localized display string for the tax amount.
    /// </summary>
    [JsonPropertyName("taxPriceDisplay")]
    public string? TaxPriceDisplay { get; set; }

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

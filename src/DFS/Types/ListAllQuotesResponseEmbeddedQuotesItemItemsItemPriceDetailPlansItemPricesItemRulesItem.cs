using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemItemsItemPriceDetailPlansItemPricesItemRulesItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Name of the rule.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Reason for applying this rule.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    /// <summary>
    /// Currency determined by the rule.
    /// </summary>
    [JsonPropertyName("outputCurrency")]
    public string? OutputCurrency { get; set; }

    /// <summary>
    /// Indicates if a trial was factored.
    /// </summary>
    [JsonPropertyName("trial")]
    public string? Trial { get; set; }

    /// <summary>
    /// Display of the final price after the rule.
    /// </summary>
    [JsonPropertyName("endPrice")]
    public string? EndPrice { get; set; }

    /// <summary>
    /// Pricing model (e.g., "PER_UNIT").
    /// </summary>
    [JsonPropertyName("priceModel")]
    public string? PriceModel { get; set; }

    /// <summary>
    /// Display of the price before the rule.
    /// </summary>
    [JsonPropertyName("startPrice")]
    public string? StartPrice { get; set; }

    /// <summary>
    /// Brief explanation of the rule.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Operation performed by the rule.
    /// </summary>
    [JsonPropertyName("operation")]
    public string? Operation { get; set; }

    /// <summary>
    /// Secondary operation detail.
    /// </summary>
    [JsonPropertyName("operation2")]
    public string? Operation2 { get; set; }

    /// <summary>
    /// NET or GROSS tax mode indicated by the rule.
    /// </summary>
    [JsonPropertyName("taxMode")]
    public string? TaxMode { get; set; }

    /// <summary>
    /// Tax rate used by the rule.
    /// </summary>
    [JsonPropertyName("taxRate")]
    public string? TaxRate { get; set; }

    /// <summary>
    /// Whether the item is tax exempt.
    /// </summary>
    [JsonPropertyName("taxExempt")]
    public string? TaxExempt { get; set; }

    /// <summary>
    /// Unit price in the context of this rule.
    /// </summary>
    [JsonPropertyName("unitPrice")]
    public string? UnitPrice { get; set; }

    /// <summary>
    /// Unit total used by the rule.
    /// </summary>
    [JsonPropertyName("unitTotal")]
    public string? UnitTotal { get; set; }

    /// <summary>
    /// Effective tax rate after the rule.
    /// </summary>
    [JsonPropertyName("effectiveTaxRate")]
    public string? EffectiveTaxRate { get; set; }

    /// <summary>
    /// Quantity used by the rule.
    /// </summary>
    [JsonPropertyName("quantity")]
    public string? Quantity { get; set; }

    /// <summary>
    /// Rounding amount for net unit price with tax.
    /// </summary>
    [JsonPropertyName("withTaxNetUnitRoundAmount")]
    public string? WithTaxNetUnitRoundAmount { get; set; }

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

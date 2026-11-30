using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemItemsItemPriceDetailPlansItemPricesItemDiscountTiersItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Minimum quantity for this tier.
    /// </summary>
    [JsonPropertyName("min")]
    public int? Min { get; set; }

    /// <summary>
    /// Unit net price with tax in this tier.
    /// </summary>
    [JsonPropertyName("withTaxUnitNetPrice")]
    public double? WithTaxUnitNetPrice { get; set; }

    /// <summary>
    /// Unit net price without tax for this tier.
    /// </summary>
    [JsonPropertyName("withoutTaxUnitNetPrice")]
    public double? WithoutTaxUnitNetPrice { get; set; }

    /// <summary>
    /// Per-unit discount amount without tax.
    /// </summary>
    [JsonPropertyName("withoutTaxUnitDiscountAmount")]
    public double? WithoutTaxUnitDiscountAmount { get; set; }

    /// <summary>
    /// Per-unit discount amount with tax included.
    /// </summary>
    [JsonPropertyName("withTaxUnitDiscountAmount")]
    public double? WithTaxUnitDiscountAmount { get; set; }

    /// <summary>
    /// Discount percentage for this tier.
    /// </summary>
    [JsonPropertyName("discountPercent")]
    public double? DiscountPercent { get; set; }

    /// <summary>
    /// Discount type (e.g., VOLUME_PERCENT_OFF).
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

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

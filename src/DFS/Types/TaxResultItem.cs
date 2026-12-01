using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Per-item preview result. An item that was evaluated has `productPath`, the prices and `tax`;
/// an item that could not be evaluated has only `error`.
/// </summary>
[Serializable]
public record TaxResultItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Product identifier/path provided in the request.
    /// </summary>
    [JsonPropertyName("productPath")]
    public string? ProductPath { get; set; }

    /// <summary>
    /// Item price excluding tax when priceMode is GROSS (or base price used to compute tax).
    /// </summary>
    [JsonPropertyName("listPrice")]
    public double? ListPrice { get; set; }

    /// <summary>
    /// Localized display string for the list price.
    /// </summary>
    [JsonPropertyName("listPriceDisplay")]
    public string? ListPriceDisplay { get; set; }

    [JsonPropertyName("tax")]
    public TaxDetail? Tax { get; set; }

    [JsonPropertyName("productTotal")]
    public ProductTotal? ProductTotal { get; set; }

    /// <summary>
    /// Error payload when previewing the item failed. Present only on items that could not be evaluated.
    /// </summary>
    [JsonPropertyName("error")]
    public TaxResultItemError? Error { get; set; }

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

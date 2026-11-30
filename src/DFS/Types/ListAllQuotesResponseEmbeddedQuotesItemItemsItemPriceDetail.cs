using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Detailed breakdown of the item's pricing.
/// </summary>
[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemItemsItemPriceDetail : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Identifier or path for this item's pricing context.
    /// </summary>
    [JsonPropertyName("path")]
    public string? Path { get; set; }

    /// <summary>
    /// Quantity used for this price detail.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Array of plan objects associated with pricing.
    /// </summary>
    [JsonPropertyName("plans")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemItemsItemPriceDetailPlansItem>? Plans { get; set; }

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

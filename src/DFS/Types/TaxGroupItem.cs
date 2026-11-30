using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record TaxGroupItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Product identifier (may be a catalog path or a virtual/non-catalog name).
    /// </summary>
    [JsonPropertyName("product")]
    public required string Product { get; set; }

    /// <summary>
    /// Pricing container for overrides and virtual/non-catalog items.
    /// </summary>
    [JsonPropertyName("pricing")]
    public TaxGroupItemPricing? Pricing { get; set; }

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

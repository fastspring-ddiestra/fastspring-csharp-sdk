using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Per-currency flat discount amounts for this tier. Required when `type` is `flat`.
/// </summary>
[Serializable]
public record MultiDiscountTierAmount : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("USD")]
    public float? Usd { get; set; }

    [JsonPropertyName("EUR")]
    public float? Eur { get; set; }

    [JsonPropertyName("GBP")]
    public float? Gbp { get; set; }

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

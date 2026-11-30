using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Per-currency flat discount amounts. Required when `type` is `flat`. All values must be greater than `0`.
/// </summary>
[Serializable]
public record DiscountConfigAmount : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// US Dollar amount.
    /// </summary>
    [JsonPropertyName("USD")]
    public float? Usd { get; set; }

    /// <summary>
    /// Euro amount.
    /// </summary>
    [JsonPropertyName("EUR")]
    public float? Eur { get; set; }

    /// <summary>
    /// British Pound amount.
    /// </summary>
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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record MultiDiscountInfo : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Indicates whether this coupon uses a multi-tier discount configuration.
    /// </summary>
    [JsonPropertyName("hasMultipleDiscounts")]
    public bool? HasMultipleDiscounts { get; set; }

    /// <summary>
    /// Array of multi-tier discount configurations. Populated only when `hasMultipleDiscounts` is `true`.
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<MultiDiscountTier>? Discounts { get; set; }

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

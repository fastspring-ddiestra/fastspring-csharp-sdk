using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Price override or discount for the add-on.
/// </summary>
[Serializable]
public record EstimateSubscriptionsRequestAddonsItemPricing : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Per-currency price map for the add-on.
    /// </summary>
    [JsonPropertyName("price")]
    public EstimateSubscriptionsRequestAddonsItemPricingPrice? Price { get; set; }

    [JsonPropertyName("discount")]
    public DiscountSubscription? Discount { get; set; }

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

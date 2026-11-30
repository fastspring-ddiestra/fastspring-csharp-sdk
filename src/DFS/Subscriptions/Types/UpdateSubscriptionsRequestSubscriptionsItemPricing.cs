using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Pricing and discount details for the subscription.
/// </summary>
[Serializable]
public record UpdateSubscriptionsRequestSubscriptionsItemPricing : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Base price for the subscription in various currencies.
    /// </summary>
    [JsonPropertyName("price")]
    public UpdateSubscriptionsRequestSubscriptionsItemPricingPrice? Price { get; set; }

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

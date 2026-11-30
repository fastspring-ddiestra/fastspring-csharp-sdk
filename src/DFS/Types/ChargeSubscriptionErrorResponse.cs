using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Error response schema returned when a subscription is rejected outright and cannot be charged. This is now limited to two cases: a hard decline on the last rebill attempt with no payment method update since, or a subscription that has exceeded its max retry limit. Routine payment failures (insufficient funds, soft decline, etc.) no longer return this response — see `ChargeSubscriptionResponse` (200) instead.
/// </summary>
[Serializable]
public record ChargeSubscriptionErrorResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("subscriptions")]
    public IEnumerable<ChargeSubscriptionErrorResponseSubscriptionsItem>? Subscriptions { get; set; }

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

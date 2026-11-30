using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ChargeSubscriptionRequestSubscriptionsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier of the subscription to charge. We recommended a max of 50 subscription IDs in a request body batch.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required string Subscription { get; set; }

    /// <summary>
    /// Optional. Simulates the charge outcome instead of performing a real transaction, for testing purposes.
    /// </summary>
    [JsonPropertyName("simulate")]
    public ChargeSubscriptionRequestSubscriptionsItemSimulate? Simulate { get; set; }

    /// <summary>
    /// Only used when `simulate` is `failure`. The FastSpringReasonCode to trigger on this simulated renewal, allowing callers to test handling of a specific decline reason.
    /// </summary>
    [JsonPropertyName("reasonCode")]
    public string? ReasonCode { get; set; }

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

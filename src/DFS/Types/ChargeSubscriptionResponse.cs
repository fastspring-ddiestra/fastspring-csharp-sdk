using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Response schema for the charge request as a whole. Note this schema covers both per-subscription successes and per-subscription payment failures (e.g., insufficient funds, soft decline) — those failures no longer trigger a `400` and instead appear here with `result: error`. Only requests that FastSpring rejects outright (hard decline blocking retry, or max retries exceeded) return a `400` with `ChargeSubscriptionErrorResponse` instead.
/// </summary>
[Serializable]
public record ChargeSubscriptionResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("subscriptions")]
    public IEnumerable<ChargeSubscriptionResponseSubscriptionsItem>? Subscriptions { get; set; }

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

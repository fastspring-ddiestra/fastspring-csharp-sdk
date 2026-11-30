using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ChargeSubscriptionErrorResponseSubscriptionsItemError : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Description of the error encountered during the subscription charge attempt. New cases: "Last transaction was hard decline. Retry is blocked until payment method updated." when the buyer has had a hard decline on the last rebill attempt and hasn't updated their payment method, and "Max retries reached." when the buyer has had repeated soft failures over the max retry limit.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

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

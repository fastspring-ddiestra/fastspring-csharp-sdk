using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ChargeSubscriptionRequest
{
    /// <summary>
    /// List of subscriptions to charge.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<ChargeSubscriptionRequestSubscriptionsItem> Subscriptions { get; set; } =
        new List<ChargeSubscriptionRequestSubscriptionsItem>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

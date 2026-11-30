using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record CancelSubscriptionsRequest
{
    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonIgnore]
    public required string SubscriptionId { get; set; }

    /// <summary>
    /// Defines when the subscription cancellation should occur:
    ///
    /// - **Default (End of billing period)**: `1` - Cancels the subscription at the end of the current billing period.
    /// - **Immediate Cancellation**: `0` - Cancels the subscription immediately.
    /// </summary>
    [JsonIgnore]
    public int? BillingPeriod { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

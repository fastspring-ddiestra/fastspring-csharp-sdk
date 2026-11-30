using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListHistorySubscriptionsRequest
{
    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonIgnore]
    public required string SubscriptionId { get; set; }

    /// <summary>
    /// Specify the item type to filter results. Valid values include `base_plan` and `add_on`.
    /// </summary>
    [JsonIgnore]
    public ListHistorySubscriptionsRequestScope? Scope { get; set; }

    /// <summary>
    /// Specify the sort order of the results. Valid values include `increasing` and `decreasing`. The default value is `decreasing`.
    /// </summary>
    [JsonIgnore]
    public ListHistorySubscriptionsRequestOrder? Order { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

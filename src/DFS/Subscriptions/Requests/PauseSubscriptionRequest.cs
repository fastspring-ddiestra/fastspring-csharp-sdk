using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record PauseSubscriptionRequest
{
    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonIgnore]
    public required string SubscriptionId { get; set; }

    /// <summary>
    /// Number of periods the subscription should be paused.
    /// </summary>
    [JsonPropertyName("pausePeriodCount")]
    public required int PausePeriodCount { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

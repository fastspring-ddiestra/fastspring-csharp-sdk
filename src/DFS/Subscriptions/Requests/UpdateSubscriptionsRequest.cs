using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record UpdateSubscriptionsRequest
{
    /// <summary>
    /// List of subscription changes to apply.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<UpdateSubscriptionsRequestSubscriptionsItem> Subscriptions { get; set; } =
        new List<UpdateSubscriptionsRequestSubscriptionsItem>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

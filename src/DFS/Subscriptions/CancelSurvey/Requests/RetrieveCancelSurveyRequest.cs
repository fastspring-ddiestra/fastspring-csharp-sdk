using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[Serializable]
public record RetrieveCancelSurveyRequest
{
    /// <summary>
    /// Unique identifier of the subscription.
    /// </summary>
    [JsonIgnore]
    public required string SubscriptionId { get; set; }

    /// <summary>
    /// Language code for localization.
    /// </summary>
    [JsonIgnore]
    public RetrieveCancelSurveyRequestLang? Lang { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

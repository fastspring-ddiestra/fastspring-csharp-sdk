using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[Serializable]
public record CreateResponseRequest
{
    /// <summary>
    /// Unique ID of the subscription for which the survey is submitted.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required string Subscription { get; set; }

    [JsonPropertyName("cancelSurvey")]
    public required CreateResponseRequestCancelSurvey CancelSurvey { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

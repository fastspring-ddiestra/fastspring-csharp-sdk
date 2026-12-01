using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Cancel survey state of a subscription. For an active subscription the response has `reasons`
/// (the cancel reasons to display); for a subscription that was already canceled it has
/// `cancelSurvey` (the reason and feedback recorded at cancellation) instead.
/// </summary>
[Serializable]
public record CancelSurveyResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Language code used for localized reason fields, or used when the cancel survey was submitted.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Site identifier for the subscription.
    /// </summary>
    [JsonPropertyName("site")]
    public string? Site { get; set; }

    /// <summary>
    /// Subscription and product metadata.
    /// </summary>
    [JsonPropertyName("subscription")]
    public CancelSurveyResponseSubscription? Subscription { get; set; }

    /// <summary>
    /// List of cancel reasons configured for this subscription. Present only when the subscription is active.
    /// </summary>
    [JsonPropertyName("reasons")]
    public IEnumerable<CancelReason>? Reasons { get; set; }

    [JsonPropertyName("cancelSurvey")]
    public CancelSurveyRecord? CancelSurvey { get; set; }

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

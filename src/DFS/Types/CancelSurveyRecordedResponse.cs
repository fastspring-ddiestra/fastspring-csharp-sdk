using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Response containing cancel survey details for a previously canceled subscription.
/// </summary>
[Serializable]
public record CancelSurveyRecordedResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Language code used when the cancel survey was submitted.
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
    public CancelSurveyRecordedResponseSubscription? Subscription { get; set; }

    [JsonPropertyName("cancelSurvey")]
    public required CancelSurveyRecord CancelSurvey { get; set; }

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

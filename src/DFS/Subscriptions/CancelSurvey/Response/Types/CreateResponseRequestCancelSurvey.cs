using DFS;
using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[Serializable]
public record CreateResponseRequestCancelSurvey : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// ID of the cancel reason selected during cancellation.
    ///
    ///
    /// If `reasonId` is provided, it overrides `reasonName`.
    ///
    ///
    /// Each ID corresponds to a predefined system reason name:
    ///   - 1 – cost
    ///   - 2 – need
    ///   - 3 – usability
    ///   - 4 – support
    ///   - 5 – integration
    ///   - 6 – alternative
    ///   - 7 – other
    /// </summary>
    [JsonPropertyName("reasonId")]
    public required CreateResponseRequestCancelSurveyReasonId ReasonId { get; set; }

    /// <summary>
    /// Optional. Used only if `reasonId` is not provided. Must exactly match a valid reason name.
    /// </summary>
    [JsonPropertyName("reasonName")]
    public CreateResponseRequestCancelSurveyReasonName? ReasonName { get; set; }

    /// <summary>
    /// Optional freeform feedback submitted by the user.
    /// </summary>
    [JsonPropertyName("feedbackText")]
    public string? FeedbackText { get; set; }

    /// <summary>
    /// Language code used for localizing cancel reason fields.
    /// </summary>
    [JsonPropertyName("lang")]
    public CreateResponseRequestCancelSurveyLang? Lang { get; set; }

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

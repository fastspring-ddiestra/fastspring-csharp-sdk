using DFS;
using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[Serializable]
public record CreateResponseResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the cancel survey record.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The cancel reason ID that was saved.
    /// </summary>
    [JsonPropertyName("reasonId")]
    public string? ReasonId { get; set; }

    /// <summary>
    /// Predefined name for the cancel reason.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Label shown to the user in the cancel survey.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// Long-form explanation of the cancel reason.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// User-submitted feedback captured during the cancellation.
    /// </summary>
    [JsonPropertyName("feedbackText")]
    public string? FeedbackText { get; set; }

    /// <summary>
    /// Language code used when the cancel survey was submitted.
    /// </summary>
    [JsonPropertyName("lang")]
    public string? Lang { get; set; }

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

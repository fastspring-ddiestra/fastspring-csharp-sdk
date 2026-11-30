using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// The cancel survey the customer submitted. Empty when the subscription was canceled without a survey response.
/// </summary>
[Serializable]
public record CancelSurveyRecord : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// ID of the cancel reason.
    /// </summary>
    [JsonPropertyName("reasonId")]
    public string? ReasonId { get; set; }

    /// <summary>
    /// Name of the cancel reason.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Display name of the cancel reason shown to users.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// Long-form explanation of the cancel reason.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Freeform feedback provided by the customer.
    /// </summary>
    [JsonPropertyName("feedbackText")]
    public string? FeedbackText { get; set; }

    /// <summary>
    /// ISO 639-1 language code of the survey.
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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Metadata for cancel reasons displayed in the survey.
/// </summary>
[Serializable]
public record CancelReason : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique ID for the cancel reason.
    /// </summary>
    [JsonPropertyName("id")]
    public CancelReasonId? Id { get; set; }

    /// <summary>
    /// Predefined name for the cancel reason.
    /// </summary>
    [JsonPropertyName("name")]
    public CancelReasonName? Name { get; set; }

    /// <summary>
    /// Label shown to users in the cancel survey UI.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// Whether the reason is currently shown in the survey.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Long-form explanation of the reason shown in the UI.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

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

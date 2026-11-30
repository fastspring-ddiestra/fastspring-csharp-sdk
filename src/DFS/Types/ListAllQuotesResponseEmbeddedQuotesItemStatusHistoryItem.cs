using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemStatusHistoryItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The status to which the quote was updated.
    /// </summary>
    [JsonPropertyName("statusUpdatedTo")]
    public string? StatusUpdatedTo { get; set; }

    /// <summary>
    /// Full name of the person (or system) updating the status.
    /// </summary>
    [JsonPropertyName("statusUpdatedByFullName")]
    public string? StatusUpdatedByFullName { get; set; }

    /// <summary>
    /// Email of the user (or system) who updated the status.
    /// </summary>
    [JsonPropertyName("statusUpdatedByEmail")]
    public string? StatusUpdatedByEmail { get; set; }

    /// <summary>
    /// Timestamp of the status update.
    /// </summary>
    [JsonPropertyName("statusUpdatedOn")]
    public DateTime? StatusUpdatedOn { get; set; }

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

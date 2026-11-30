using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record GetEventsResponseUnprocessedEventsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Identifier for the event in data array.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Indicates if this event has been processed.
    /// </summary>
    [JsonPropertyName("processed")]
    public bool? Processed { get; set; }

    /// <summary>
    /// Creation timestamp of the event.
    /// </summary>
    [JsonPropertyName("created")]
    public long? Created { get; set; }

    [JsonPropertyName("type")]
    public EventType? Type { get; set; }

    /// <summary>
    /// Indicates if the event occurred in a live environment.
    /// </summary>
    [JsonPropertyName("live")]
    public bool? Live { get; set; }

    /// <summary>
    /// Detailed data associated with the event.
    /// </summary>
    [JsonPropertyName("data")]
    public GetEventsResponseUnprocessedEventsItemData? Data { get; set; }

    /// <summary>
    /// Unique identifier for the specific event.
    /// </summary>
    [JsonPropertyName("event")]
    public string? Event { get; set; }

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

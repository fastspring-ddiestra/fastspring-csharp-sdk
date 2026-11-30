using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Detailed data associated with the event.
/// </summary>
[Serializable]
public record GetEventsResponseUnprocessedEventsItemData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Identifier associated with the event.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Account identifier for the event.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// Contact details for the event.
    /// </summary>
    [JsonPropertyName("contact")]
    public GetEventsResponseUnprocessedEventsItemDataContact? Contact { get; set; }

    /// <summary>
    /// Address details associated with the account.
    /// </summary>
    [JsonPropertyName("address")]
    public GetEventsResponseUnprocessedEventsItemDataAddress? Address { get; set; }

    /// <summary>
    /// Two-letter language code (<see href="https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes">ISO 639</see>).
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Two-letter country code (<see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO 3166-1 alpha-2</see>).
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    [JsonPropertyName("lookup")]
    public GetEventsResponseUnprocessedEventsItemDataLookup? Lookup { get; set; }

    /// <summary>
    /// FastSpring account URL.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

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

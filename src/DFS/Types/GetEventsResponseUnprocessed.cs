using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record GetEventsResponseUnprocessed : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The action performed by the API.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// The result of the action (e.g., success or error).
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; set; }

    /// <summary>
    /// Current page of results, if pagination is used.
    /// </summary>
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    /// <summary>
    /// Maximum number of results per page, if pagination is used.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    /// <summary>
    /// The next page number of results returned.
    /// </summary>
    [JsonPropertyName("nextPage")]
    public int? NextPage { get; set; }

    /// <summary>
    /// Total number of events returned in the response.
    /// </summary>
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    /// <summary>
    /// List of events returned by the API.
    /// </summary>
    [JsonPropertyName("events")]
    public IEnumerable<GetEventsResponseUnprocessedEventsItem>? Events { get; set; }

    /// <summary>
    /// Detailed data related to each event, repeating the structure of the 'events' object.
    /// </summary>
    [JsonPropertyName("data")]
    public IEnumerable<GetEventsResponseUnprocessedDataItem>? Data { get; set; }

    /// <summary>
    /// Indicates if there are more results available. The response will return up to 25 unique events. If there are more than 25 results, the return contains a "more" attribute.
    /// </summary>
    [JsonPropertyName("more")]
    public bool? More { get; set; }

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

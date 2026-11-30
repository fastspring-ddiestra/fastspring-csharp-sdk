using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemItemsItemNotificationsItemIntervalsItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unit of interval (day, week, etc.).
    /// </summary>
    [JsonPropertyName("intervalUnit")]
    public string? IntervalUnit { get; set; }

    /// <summary>
    /// Length of each interval.
    /// </summary>
    [JsonPropertyName("intervalLength")]
    public int? IntervalLength { get; set; }

    /// <summary>
    /// Number of times to repeat, if applicable.
    /// </summary>
    [JsonPropertyName("intervalCount")]
    public int? IntervalCount { get; set; }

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

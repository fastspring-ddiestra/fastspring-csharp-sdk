using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemItemsItemNotificationsItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Type of notification (e.g., PAYMENT_REMINDER).
    /// </summary>
    [JsonPropertyName("notificationType")]
    public string? NotificationType { get; set; }

    /// <summary>
    /// Indicates if the notification is enabled.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Interval definitions for sending notifications.
    /// </summary>
    [JsonPropertyName("intervals")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemItemsItemNotificationsItemIntervalsItem>? Intervals { get; set; }

    /// <summary>
    /// Unit for the first notification interval.
    /// </summary>
    [JsonPropertyName("firstIntervalUnit")]
    public string? FirstIntervalUnit { get; set; }

    /// <summary>
    /// Length of the first interval.
    /// </summary>
    [JsonPropertyName("firstIntervalLength")]
    public int? FirstIntervalLength { get; set; }

    /// <summary>
    /// How many times the first interval repeats.
    /// </summary>
    [JsonPropertyName("firstIntervalCount")]
    public int? FirstIntervalCount { get; set; }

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

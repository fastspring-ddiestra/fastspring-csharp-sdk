using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Flattened response structure used when retrieving group details via GET.
/// </summary>
[Serializable]
public record CoTermDetailResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The action performed.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// The result of the operation.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; set; }

    /// <summary>
    /// Unique identifier for the co-term group.
    /// </summary>
    [JsonPropertyName("coTermGroupId")]
    public string? CoTermGroupId { get; set; }

    /// <summary>
    /// Display name of the group.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// Account ID associated with the group.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// The ID of the order that initiated the group.
    /// </summary>
    [JsonPropertyName("initialOrder")]
    public string? InitialOrder { get; set; }

    /// <summary>
    /// Timestamp of the next billing period start.
    /// </summary>
    [JsonPropertyName("nextPeriodDate")]
    public long? NextPeriodDate { get; set; }

    /// <summary>
    /// Human-readable display of the next billing date.
    /// </summary>
    [JsonPropertyName("nextPeriodDateDisplay")]
    public string? NextPeriodDateDisplay { get; set; }

    /// <summary>
    /// ISO8601 formatted string of the next billing date.
    /// </summary>
    [JsonPropertyName("nextPeriodDateDisplayISO8601")]
    public string? NextPeriodDateDisplayIso8601 { get; set; }

    [JsonPropertyName("groupingCriteria")]
    public GroupingCriteria? GroupingCriteria { get; set; }

    /// <summary>
    /// List of subscriptions currently in the group.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<SubscriptionDetail>? Subscriptions { get; set; }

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

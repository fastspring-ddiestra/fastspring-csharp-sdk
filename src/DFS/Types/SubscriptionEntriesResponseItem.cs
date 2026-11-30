using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record SubscriptionEntriesResponseItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the subscription order.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Date when the subscription entry begins.
    /// </summary>
    [JsonPropertyName("beginEntryDate")]
    public DateOnly? BeginEntryDate { get; set; }

    /// <summary>
    /// Start date of the subscription period.
    /// </summary>
    [JsonPropertyName("beginPeriodDate")]
    public DateOnly? BeginPeriodDate { get; set; }

    /// <summary>
    /// End date of the subscription period.
    /// </summary>
    [JsonPropertyName("endPeriodDate")]
    public DateOnly? EndPeriodDate { get; set; }

    /// <summary>
    /// Details about the order associated with the subscription.
    /// </summary>
    [JsonPropertyName("order")]
    public SubscriptionEntriesResponseItemOrder? Order { get; set; }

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

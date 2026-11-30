using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Detailed information about a subscription in a group.
/// </summary>
[Serializable]
public record SubscriptionDetail : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The subscription ID.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    /// <summary>
    /// The product path associated with the subscription.
    /// </summary>
    [JsonPropertyName("baseSubscriptionProduct")]
    public string? BaseSubscriptionProduct { get; set; }

    /// <summary>
    /// The display name of the product.
    /// </summary>
    [JsonPropertyName("baseSubscriptionProductDisplay")]
    public string? BaseSubscriptionProductDisplay { get; set; }

    /// <summary>
    /// Timestamp of the current period start.
    /// </summary>
    [JsonPropertyName("periodStartDate")]
    public long? PeriodStartDate { get; set; }

    /// <summary>
    /// Human-readable display of the start date.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplay")]
    public string? PeriodStartDateDisplay { get; set; }

    /// <summary>
    /// ISO8601 formatted start date.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplayISO8601")]
    public string? PeriodStartDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Timestamp of the next billing date.
    /// </summary>
    [JsonPropertyName("nextPeriodDate")]
    public long? NextPeriodDate { get; set; }

    /// <summary>
    /// Human-readable display of the next billing date.
    /// </summary>
    [JsonPropertyName("nextPeriodDateDisplay")]
    public string? NextPeriodDateDisplay { get; set; }

    /// <summary>
    /// ISO8601 formatted next billing date.
    /// </summary>
    [JsonPropertyName("nextPeriodDateDisplayISO8601")]
    public string? NextPeriodDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Current status of the subscription relative to co-terming.
    /// </summary>
    [JsonPropertyName("coTermStatus")]
    public string? CoTermStatus { get; set; }

    /// <summary>
    /// The formatted renewal amount.
    /// </summary>
    [JsonPropertyName("renewalAmount")]
    public string? RenewalAmount { get; set; }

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

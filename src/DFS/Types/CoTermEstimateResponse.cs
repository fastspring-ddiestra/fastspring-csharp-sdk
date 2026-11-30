using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Response containing pricing and proration estimates.
/// </summary>
[Serializable]
public record CoTermEstimateResponse : IJsonOnDeserialized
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
    /// Account ID associated with the group.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// The currency code for the estimate.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// The timezone used for the estimate dates.
    /// </summary>
    [JsonPropertyName("UTC")]
    public string? Utc { get; set; }

    /// <summary>
    /// Timestamp of the estimated period start.
    /// </summary>
    [JsonPropertyName("periodStartDate")]
    public long? PeriodStartDate { get; set; }

    /// <summary>
    /// Human-readable display of the period start date.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplay")]
    public string? PeriodStartDateDisplay { get; set; }

    /// <summary>
    /// ISO8601 formatted string of the period start date.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplayISO8601")]
    public string? PeriodStartDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Timestamp of the estimated period end.
    /// </summary>
    [JsonPropertyName("periodEndDate")]
    public long? PeriodEndDate { get; set; }

    /// <summary>
    /// Human-readable display of the period end date.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplay")]
    public string? PeriodEndDateDisplay { get; set; }

    /// <summary>
    /// ISO8601 formatted string of the period end date.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplayISO8601")]
    public string? PeriodEndDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Detailed breakdown of the estimate per subscription.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<SubscriptionEstimate>? Subscriptions { get; set; }

    [JsonPropertyName("amountDueTotal")]
    public AmountDue? AmountDueTotal { get; set; }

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

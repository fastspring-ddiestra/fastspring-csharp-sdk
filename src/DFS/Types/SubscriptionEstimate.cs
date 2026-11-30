using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Estimation details for a single subscription.
/// </summary>
[Serializable]
public record SubscriptionEstimate : IJsonOnDeserialized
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
    /// Currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Timezone code.
    /// </summary>
    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    /// <summary>
    /// Timestamp of the period start.
    /// </summary>
    [JsonPropertyName("periodStartDate")]
    public long? PeriodStartDate { get; set; }

    /// <summary>
    /// Display string for period start.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplay")]
    public string? PeriodStartDateDisplay { get; set; }

    /// <summary>
    /// ISO8601 string for period start.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplayISO8601")]
    public string? PeriodStartDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Timestamp of the period end.
    /// </summary>
    [JsonPropertyName("periodEndDate")]
    public long? PeriodEndDate { get; set; }

    /// <summary>
    /// Display string for period end.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplay")]
    public string? PeriodEndDateDisplay { get; set; }

    /// <summary>
    /// ISO8601 string for period end.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplayISO8601")]
    public string? PeriodEndDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Number of periods remaining.
    /// </summary>
    [JsonPropertyName("remainingPeriods")]
    public int? RemainingPeriods { get; set; }

    /// <summary>
    /// Timestamp of the next charge.
    /// </summary>
    [JsonPropertyName("nextChargeDate")]
    public long? NextChargeDate { get; set; }

    /// <summary>
    /// Display string for next charge.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplay")]
    public string? NextChargeDateDisplay { get; set; }

    /// <summary>
    /// ISO8601 string for next charge.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplayISO8601")]
    public string? NextChargeDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Whether the subscription supports proration.
    /// </summary>
    [JsonPropertyName("isProratable")]
    public bool? IsProratable { get; set; }

    /// <summary>
    /// Status of the proration calculation.
    /// </summary>
    [JsonPropertyName("prorationStatus")]
    public string? ProrationStatus { get; set; }

    [JsonPropertyName("currentPlan")]
    public PlanSnapshot? CurrentPlan { get; set; }

    [JsonPropertyName("proposedPlan")]
    public PlanSnapshot? ProposedPlan { get; set; }

    [JsonPropertyName("amountDue")]
    public AmountDue? AmountDue { get; set; }

    [JsonPropertyName("discountTotals")]
    public DiscountTotals? DiscountTotals { get; set; }

    /// <summary>
    /// Overall status of the estimate for this subscription.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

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

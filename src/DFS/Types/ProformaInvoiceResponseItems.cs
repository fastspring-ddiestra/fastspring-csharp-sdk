using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details of the items in the proforma invoice.
/// </summary>
[Serializable]
public record ProformaInvoiceResponseItems : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    /// <summary>
    /// Currency of the items.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Timezone of the items.
    /// </summary>
    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    /// <summary>
    /// Start date of the period in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("periodStartDate")]
    public long? PeriodStartDate { get; set; }

    /// <summary>
    /// Human-readable format of the start date.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplay")]
    public string? PeriodStartDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 format of the start date.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplayISO8601")]
    public string? PeriodStartDateDisplayIso8601 { get; set; }

    /// <summary>
    /// End date of the period in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("periodEndDate")]
    public long? PeriodEndDate { get; set; }

    /// <summary>
    /// Human-readable format of the end date.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplay")]
    public string? PeriodEndDateDisplay { get; set; }

    /// <summary>
    /// End date of the period in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplayISO8601")]
    public string? PeriodEndDateDisplayIso8601 { get; set; }

    /// <summary>
    /// End date of the subscription.
    /// </summary>
    [JsonPropertyName("endDate")]
    public string? EndDate { get; set; }

    /// <summary>
    /// End date of the subscription in human-readable format.
    /// </summary>
    [JsonPropertyName("endDateDisplay")]
    public string? EndDateDisplay { get; set; }

    /// <summary>
    /// End date of the subscription in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("endDateDisplayISO8601")]
    public string? EndDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Number of remaining periods.
    /// </summary>
    [JsonPropertyName("remainingPeriods")]
    public int? RemainingPeriods { get; set; }

    /// <summary>
    /// Next charge date in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("nextChargeDate")]
    public long? NextChargeDate { get; set; }

    /// <summary>
    /// Next charge date in human-readable format.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplay")]
    public string? NextChargeDateDisplay { get; set; }

    /// <summary>
    /// Next charge date in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplayISO8601")]
    public string? NextChargeDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Indicates if the subscription is proratable.
    /// </summary>
    [JsonPropertyName("isProratable")]
    public bool? IsProratable { get; set; }

    /// <summary>
    /// Proration status of the subscription.
    /// </summary>
    [JsonPropertyName("prorationStatus")]
    public string? ProrationStatus { get; set; }

    /// <summary>
    /// Current plan details.
    /// </summary>
    [JsonPropertyName("currentPlan")]
    public ProformaInvoiceResponseItemsCurrentPlan? CurrentPlan { get; set; }

    /// <summary>
    /// Proposed plan details.
    /// </summary>
    [JsonPropertyName("proposedPlan")]
    public ProformaInvoiceResponseItemsProposedPlan? ProposedPlan { get; set; }

    /// <summary>
    /// Details of the amount due.
    /// </summary>
    [JsonPropertyName("amountDue")]
    public ProformaInvoiceResponseItemsAmountDue? AmountDue { get; set; }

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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record EstimateSubscriptionSuccessResponse : IJsonOnDeserialized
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
    /// The subscription currency.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// The timezone of the subscription.
    /// </summary>
    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    /// <summary>
    /// Start date of the current billing period in epoch milliseconds.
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
    /// End date of the current billing period in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("periodEndDate")]
    public long? PeriodEndDate { get; set; }

    /// <summary>
    /// Human-readable format of the end date.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplay")]
    public string? PeriodEndDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 format of the end date.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplayISO8601")]
    public string? PeriodEndDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Indicates whether this subscription change is eligible for proration.
    /// </summary>
    [JsonPropertyName("isProratable")]
    public bool? IsProratable { get; set; }

    /// <summary>
    /// Indicates whether proration is available for this subscription change.
    /// When `Available`, the estimated charge or credit shown in this response
    /// will apply when you confirm the plan change. All other values indicate
    /// that proration cannot proceed and the reason why.
    ///
    /// Possible values:
    ///
    /// - `Available` — Proration is available.
    /// - `The subscription is inactive.` — The subscription must be active for proration to apply.
    /// - `The subscription is scheduled to be paused.` — Proration is not available while a pause is scheduled.
    /// - `The subscription is currently paused.` — Proration cannot be applied to a paused subscription.
    /// - `The subscription doesn't have a payment method on file.` — A payment method is required for proration.
    /// - `The payment method associated with the subscription can't be used for proration.` — The current payment method does not support proration.
    /// - `Subscriptions in the trial period are not eligible for proration.` — Trial subscriptions cannot be prorated.
    /// - `Subscriptions in the trial period are not eligible for proration. The subscription is scheduled to be paused.` — Combined trial and scheduled-pause condition.
    /// - `Managed subscriptions are not eligible for proration.` — Managed subscriptions use a separate billing flow.
    /// - `The subscription is either currently on, or has passed the re-bill and can't be prorated.` — The subscription is at or past its re-bill date.
    /// - `The subscription can't be prorated since there are no successful payments posted to it.` — At least one successful payment is required.
    /// - `The subscription can't be prorated as the payment is no longer refundable.` — The refund window for the current period has closed.
    /// </summary>
    [JsonPropertyName("prorationStatus")]
    public string? ProrationStatus { get; set; }

    /// <summary>
    /// Subscription end date, if set. Null for indefinitely-renewing subscriptions.
    /// </summary>
    [JsonPropertyName("endDate")]
    public string? EndDate { get; set; }

    /// <summary>
    /// Human-readable format of the subscription end date.
    /// </summary>
    [JsonPropertyName("endDateDisplay")]
    public string? EndDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 format of the subscription end date.
    /// </summary>
    [JsonPropertyName("endDateDisplayISO8601")]
    public string? EndDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Number of remaining billing periods. Returns `-1` for indefinite renewal.
    /// </summary>
    [JsonPropertyName("remainingPeriods")]
    public int? RemainingPeriods { get; set; }

    /// <summary>
    /// Date of the next scheduled charge in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("nextChargeDate")]
    public long? NextChargeDate { get; set; }

    /// <summary>
    /// Human-readable format of the next charge date.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplay")]
    public string? NextChargeDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 format of the next charge date.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplayISO8601")]
    public string? NextChargeDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Discount amounts broken down by type.
    /// </summary>
    [JsonPropertyName("discountTotals")]
    public EstimateSubscriptionSuccessResponseDiscountTotals? DiscountTotals { get; set; }

    /// <summary>
    /// Details of the current subscription plan.
    /// </summary>
    [JsonPropertyName("currentPlan")]
    public EstimateSubscriptionSuccessResponseCurrentPlan? CurrentPlan { get; set; }

    /// <summary>
    /// Details of the proposed subscription plan.
    /// </summary>
    [JsonPropertyName("proposedPlan")]
    public EstimateSubscriptionSuccessResponseProposedPlan? ProposedPlan { get; set; }

    /// <summary>
    /// Details of the amount due for the proration.
    /// </summary>
    [JsonPropertyName("amountDue")]
    public EstimateSubscriptionSuccessResponseAmountDue? AmountDue { get; set; }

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

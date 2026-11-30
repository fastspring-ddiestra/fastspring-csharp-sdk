using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Detailed subscription information.
/// </summary>
[Serializable]
public record PauseSubscriptionResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Quote associated with the subscription, if any.
    /// </summary>
    [JsonPropertyName("quote")]
    public string? Quote { get; set; }

    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    /// <summary>
    /// Indicates if the subscription is active.
    /// </summary>
    [JsonPropertyName("active")]
    public bool? Active { get; set; }

    /// <summary>
    /// Current state of the subscription (e.g., active, paused).
    /// </summary>
    [JsonPropertyName("state")]
    public string? State { get; set; }

    /// <summary>
    /// Indicates if the subscription can be paused by the buyer.
    /// </summary>
    [JsonPropertyName("isSubscriptionEligibleForPauseByBuyer")]
    public bool? IsSubscriptionEligibleForPauseByBuyer { get; set; }

    /// <summary>
    /// Indicates if a pause is scheduled for the subscription.
    /// </summary>
    [JsonPropertyName("isPauseScheduled")]
    public bool? IsPauseScheduled { get; set; }

    /// <summary>
    /// Timestamp of the last change in milliseconds.
    /// </summary>
    [JsonPropertyName("changed")]
    public long? Changed { get; set; }

    /// <summary>
    /// Value of the last change in milliseconds.
    /// </summary>
    [JsonPropertyName("changedValue")]
    public long? ChangedValue { get; set; }

    /// <summary>
    /// Timestamp of the last change in seconds.
    /// </summary>
    [JsonPropertyName("changedInSeconds")]
    public long? ChangedInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the last change date.
    /// </summary>
    [JsonPropertyName("changedDisplay")]
    public string? ChangedDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted last change date.
    /// </summary>
    [JsonPropertyName("changedDisplayISO8601")]
    public DateOnly? ChangedDisplayIso8601 { get; set; }

    /// <summary>
    /// Email-friendly formatted last change date.
    /// </summary>
    [JsonPropertyName("changedDisplayEmailEnhancements")]
    public string? ChangedDisplayEmailEnhancements { get; set; }

    /// <summary>
    /// Email-friendly formatted last change date with time.
    /// </summary>
    [JsonPropertyName("changedDisplayEmailEnhancementsWithTime")]
    public string? ChangedDisplayEmailEnhancementsWithTime { get; set; }

    /// <summary>
    /// Indicates if the subscription is live or in test mode.
    /// </summary>
    [JsonPropertyName("live")]
    public bool? Live { get; set; }

    /// <summary>
    /// Currency code of the subscription.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Identifier for the account associated with the subscription.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// Identifier for the subscription product.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// SKU of the subscription product, if available.
    /// </summary>
    [JsonPropertyName("sku")]
    public string? Sku { get; set; }

    /// <summary>
    /// Display name of the subscription product.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// Quantity of the subscription product.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Indicates if the subscription is ad hoc.
    /// </summary>
    [JsonPropertyName("adhoc")]
    public bool? Adhoc { get; set; }

    /// <summary>
    /// Indicates if the subscription auto-renews.
    /// </summary>
    [JsonPropertyName("autoRenew")]
    public bool? AutoRenew { get; set; }

    /// <summary>
    /// Price of the subscription.
    /// </summary>
    [JsonPropertyName("price")]
    public float? Price { get; set; }

    /// <summary>
    /// Formatted price of the subscription.
    /// </summary>
    [JsonPropertyName("priceDisplay")]
    public string? PriceDisplay { get; set; }

    /// <summary>
    /// Price in the payout currency.
    /// </summary>
    [JsonPropertyName("priceInPayoutCurrency")]
    public float? PriceInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted price in the payout currency.
    /// </summary>
    [JsonPropertyName("priceInPayoutCurrencyDisplay")]
    public string? PriceInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Discount applied to the subscription.
    /// </summary>
    [JsonPropertyName("discount")]
    public float? Discount { get; set; }

    /// <summary>
    /// Formatted display of the discount.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// Discount in the payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrency")]
    public float? DiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted discount in the payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrencyDisplay")]
    public string? DiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Subtotal of the subscription.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public float? Subtotal { get; set; }

    /// <summary>
    /// Formatted display of the subtotal.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Subtotal in the payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrency")]
    public float? SubtotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted subtotal in the payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrencyDisplay")]
    public string? SubtotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Timestamp for the next billing date (in milliseconds).
    /// </summary>
    [JsonPropertyName("next")]
    public long? Next { get; set; }

    /// <summary>
    /// Value of the next billing date in milliseconds.
    /// </summary>
    [JsonPropertyName("nextValue")]
    public long? NextValue { get; set; }

    /// <summary>
    /// Timestamp for the next billing date in seconds.
    /// </summary>
    [JsonPropertyName("nextInSeconds")]
    public long? NextInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the next billing date.
    /// </summary>
    [JsonPropertyName("nextDisplay")]
    public string? NextDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted next billing date.
    /// </summary>
    [JsonPropertyName("nextDisplayISO8601")]
    public DateOnly? NextDisplayIso8601 { get; set; }

    /// <summary>
    /// End date of the subscription, if applicable.
    /// </summary>
    [JsonPropertyName("end")]
    public string? End { get; set; }

    /// <summary>
    /// Value of the end date of the subscription, if applicable.
    /// </summary>
    [JsonPropertyName("endValue")]
    public string? EndValue { get; set; }

    /// <summary>
    /// End date of the subscription in seconds.
    /// </summary>
    [JsonPropertyName("endInSeconds")]
    public long? EndInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the end date of the subscription.
    /// </summary>
    [JsonPropertyName("endDisplay")]
    public string? EndDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted end date of the subscription.
    /// </summary>
    [JsonPropertyName("endDisplayISO8601")]
    public DateOnly? EndDisplayIso8601 { get; set; }

    /// <summary>
    /// Date the subscription was canceled, if applicable.
    /// </summary>
    [JsonPropertyName("canceledDate")]
    public string? CanceledDate { get; set; }

    /// <summary>
    /// Value of the canceled date of the subscription.
    /// </summary>
    [JsonPropertyName("canceledDateValue")]
    public string? CanceledDateValue { get; set; }

    /// <summary>
    /// Timestamp of the canceled date in seconds.
    /// </summary>
    [JsonPropertyName("canceledDateInSeconds")]
    public long? CanceledDateInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the canceled date.
    /// </summary>
    [JsonPropertyName("canceledDateDisplay")]
    public string? CanceledDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted canceled date.
    /// </summary>
    [JsonPropertyName("canceledDateDisplayISO8601")]
    public DateOnly? CanceledDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Date the subscription was deactivated, if applicable.
    /// </summary>
    [JsonPropertyName("deactivationDate")]
    public string? DeactivationDate { get; set; }

    /// <summary>
    /// Value of the deactivation date of the subscription.
    /// </summary>
    [JsonPropertyName("deactivationDateValue")]
    public string? DeactivationDateValue { get; set; }

    /// <summary>
    /// Deactivation date of the subscription in seconds.
    /// </summary>
    [JsonPropertyName("deactivationDateInSeconds")]
    public long? DeactivationDateInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the deactivation date.
    /// </summary>
    [JsonPropertyName("deactivationDateDisplay")]
    public string? DeactivationDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted deactivation date.
    /// </summary>
    [JsonPropertyName("deactivationDateDisplayISO8601")]
    public DateOnly? DeactivationDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Sequence number of the subscription's billing cycle.
    /// </summary>
    [JsonPropertyName("sequence")]
    public int? Sequence { get; set; }

    /// <summary>
    /// Total number of billing periods, if applicable.
    /// </summary>
    [JsonPropertyName("periods")]
    public string? Periods { get; set; }

    /// <summary>
    /// Remaining billing periods, if applicable.
    /// </summary>
    [JsonPropertyName("remainingPeriods")]
    public string? RemainingPeriods { get; set; }

    /// <summary>
    /// Timestamp of the subscription start date in milliseconds.
    /// </summary>
    [JsonPropertyName("begin")]
    public long? Begin { get; set; }

    /// <summary>
    /// Value of the subscription start date in milliseconds.
    /// </summary>
    [JsonPropertyName("beginValue")]
    public long? BeginValue { get; set; }

    /// <summary>
    /// Subscription start date in seconds.
    /// </summary>
    [JsonPropertyName("beginInSeconds")]
    public long? BeginInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the subscription start date.
    /// </summary>
    [JsonPropertyName("beginDisplay")]
    public string? BeginDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted subscription start date.
    /// </summary>
    [JsonPropertyName("beginDisplayISO8601")]
    public DateOnly? BeginDisplayIso8601 { get; set; }

    /// <summary>
    /// Email-friendly formatted subscription start date.
    /// </summary>
    [JsonPropertyName("beginDisplayEmailEnhancements")]
    public string? BeginDisplayEmailEnhancements { get; set; }

    /// <summary>
    /// Email-friendly formatted subscription start date with time.
    /// </summary>
    [JsonPropertyName("beginDisplayEmailEnhancementsWithTime")]
    public string? BeginDisplayEmailEnhancementsWithTime { get; set; }

    /// <summary>
    /// Email-friendly formatted next billing date.
    /// </summary>
    [JsonPropertyName("nextDisplayEmailEnhancements")]
    public string? NextDisplayEmailEnhancements { get; set; }

    /// <summary>
    /// Email-friendly formatted next billing date with time.
    /// </summary>
    [JsonPropertyName("nextDisplayEmailEnhancementsWithTime")]
    public string? NextDisplayEmailEnhancementsWithTime { get; set; }

    /// <summary>
    /// Unit of the billing interval (e.g., year, month).
    /// </summary>
    [JsonPropertyName("intervalUnit")]
    public string? IntervalUnit { get; set; }

    /// <summary>
    /// Abbreviation for the billing interval unit.
    /// </summary>
    [JsonPropertyName("intervalUnitAbbreviation")]
    public string? IntervalUnitAbbreviation { get; set; }

    /// <summary>
    /// Length of the billing interval.
    /// </summary>
    [JsonPropertyName("intervalLength")]
    public int? IntervalLength { get; set; }

    /// <summary>
    /// Indicates if the interval length is greater than one.
    /// </summary>
    [JsonPropertyName("intervalLengthGtOne")]
    public bool? IntervalLengthGtOne { get; set; }

    /// <summary>
    /// Currency for the next charge.
    /// </summary>
    [JsonPropertyName("nextChargeCurrency")]
    public string? NextChargeCurrency { get; set; }

    /// <summary>
    /// Timestamp for the next charge date in milliseconds.
    /// </summary>
    [JsonPropertyName("nextChargeDate")]
    public long? NextChargeDate { get; set; }

    /// <summary>
    /// Value of the next charge date in milliseconds.
    /// </summary>
    [JsonPropertyName("nextChargeDateValue")]
    public long? NextChargeDateValue { get; set; }

    /// <summary>
    /// Next charge date in seconds.
    /// </summary>
    [JsonPropertyName("nextChargeDateInSeconds")]
    public long? NextChargeDateInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the next charge date.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplay")]
    public string? NextChargeDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted next charge date.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplayISO8601")]
    public DateOnly? NextChargeDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Pre-tax amount of the next charge.
    /// </summary>
    [JsonPropertyName("nextChargePreTax")]
    public float? NextChargePreTax { get; set; }

    /// <summary>
    /// Formatted pre-tax amount of the next charge.
    /// </summary>
    [JsonPropertyName("nextChargePreTaxDisplay")]
    public string? NextChargePreTaxDisplay { get; set; }

    /// <summary>
    /// Pre-tax amount of the next charge in the payout currency.
    /// </summary>
    [JsonPropertyName("nextChargePreTaxInPayoutCurrency")]
    public float? NextChargePreTaxInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted pre-tax amount in the payout currency.
    /// </summary>
    [JsonPropertyName("nextChargePreTaxInPayoutCurrencyDisplay")]
    public string? NextChargePreTaxInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total amount of the next charge.
    /// </summary>
    [JsonPropertyName("nextChargeTotal")]
    public float? NextChargeTotal { get; set; }

    /// <summary>
    /// Formatted total amount of the next charge.
    /// </summary>
    [JsonPropertyName("nextChargeTotalDisplay")]
    public string? NextChargeTotalDisplay { get; set; }

    /// <summary>
    /// Total amount in the payout currency.
    /// </summary>
    [JsonPropertyName("nextChargeTotalInPayoutCurrency")]
    public float? NextChargeTotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted total amount in the payout currency.
    /// </summary>
    [JsonPropertyName("nextChargeTotalInPayoutCurrencyDisplay")]
    public string? NextChargeTotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Type of the next notification (e.g., PAYMENT_REMINDER).
    /// </summary>
    [JsonPropertyName("nextNotificationType")]
    public string? NextNotificationType { get; set; }

    /// <summary>
    /// Timestamp for the next notification date in milliseconds.
    /// </summary>
    [JsonPropertyName("nextNotificationDate")]
    public long? NextNotificationDate { get; set; }

    /// <summary>
    /// Value of the next notification date in milliseconds.
    /// </summary>
    [JsonPropertyName("nextNotificationDateValue")]
    public long? NextNotificationDateValue { get; set; }

    /// <summary>
    /// Next notification date in seconds.
    /// </summary>
    [JsonPropertyName("nextNotificationDateInSeconds")]
    public long? NextNotificationDateInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the next notification date.
    /// </summary>
    [JsonPropertyName("nextNotificationDateDisplay")]
    public string? NextNotificationDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted next notification date.
    /// </summary>
    [JsonPropertyName("nextNotificationDateDisplayISO8601")]
    public DateOnly? NextNotificationDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Details about the payment reminder interval.
    /// </summary>
    [JsonPropertyName("paymentReminder")]
    public PauseSubscriptionResponsePaymentReminder? PaymentReminder { get; set; }

    /// <summary>
    /// Details about overdue payment settings.
    /// </summary>
    [JsonPropertyName("paymentOverdue")]
    public PauseSubscriptionResponsePaymentOverdue? PaymentOverdue { get; set; }

    /// <summary>
    /// Settings related to subscription cancellation.
    /// </summary>
    [JsonPropertyName("cancellationSetting")]
    public PauseSubscriptionResponseCancellationSetting? CancellationSetting { get; set; }

    /// <summary>
    /// Timestamp of the pause date in milliseconds.
    /// </summary>
    [JsonPropertyName("pauseDate")]
    public long? PauseDate { get; set; }

    /// <summary>
    /// Value of the pause date in milliseconds.
    /// </summary>
    [JsonPropertyName("pauseDateValue")]
    public long? PauseDateValue { get; set; }

    /// <summary>
    /// Pause date in seconds.
    /// </summary>
    [JsonPropertyName("pauseDateInSeconds")]
    public long? PauseDateInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the pause date.
    /// </summary>
    [JsonPropertyName("pauseDateDisplay")]
    public string? PauseDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted pause date.
    /// </summary>
    [JsonPropertyName("pauseDateDisplayISO8601")]
    public DateOnly? PauseDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Timestamp of the resume date in milliseconds.
    /// </summary>
    [JsonPropertyName("resumeDate")]
    public long? ResumeDate { get; set; }

    /// <summary>
    /// Value of the resume date in milliseconds.
    /// </summary>
    [JsonPropertyName("resumeDateValue")]
    public long? ResumeDateValue { get; set; }

    /// <summary>
    /// Resume date in seconds.
    /// </summary>
    [JsonPropertyName("resumeDateInSeconds")]
    public long? ResumeDateInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the resume date.
    /// </summary>
    [JsonPropertyName("resumeDateDisplay")]
    public string? ResumeDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted resume date.
    /// </summary>
    [JsonPropertyName("resumeDateDisplayISO8601")]
    public DateOnly? ResumeDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Fulfillment details for the subscription.
    /// </summary>
    [JsonPropertyName("fulfillments")]
    public Dictionary<string, object?>? Fulfillments { get; set; }

    /// <summary>
    /// Array of instruction objects providing details about subscription periods.
    /// </summary>
    [JsonPropertyName("instructions")]
    public IEnumerable<PauseSubscriptionResponseInstructionsItem>? Instructions { get; set; }

    /// <summary>
    /// Unique identifier for the initial order associated with the subscription.
    /// </summary>
    [JsonPropertyName("initialOrderId")]
    public string? InitialOrderId { get; set; }

    /// <summary>
    /// Reference number for the initial order associated with the subscription.
    /// </summary>
    [JsonPropertyName("initialOrderReference")]
    public string? InitialOrderReference { get; set; }

    /// <summary>
    /// Action performed on the subscription.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// Result of the action performed, indicating success or failure.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; set; }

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

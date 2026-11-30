using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Proposed plan details.
/// </summary>
[Serializable]
public record ProformaInvoiceResponseItemsProposedPlan : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Display name of the proposed plan.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// Product code of the proposed plan.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Billing frequency of the proposed plan.
    /// </summary>
    [JsonPropertyName("billingFrequency")]
    public string? BillingFrequency { get; set; }

    /// <summary>
    /// Price of the proposed plan.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// Price display of the proposed plan.
    /// </summary>
    [JsonPropertyName("priceDisplay")]
    public string? PriceDisplay { get; set; }

    /// <summary>
    /// Discount on the proposed plan.
    /// </summary>
    [JsonPropertyName("discount")]
    public double? Discount { get; set; }

    /// <summary>
    /// Discount display on the proposed plan.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// List of discounts applied to the proposed plan.
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<DiscountAddOn>? Discounts { get; set; }

    /// <summary>
    /// Quantity of the proposed plan.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Subtotal amount of the proposed plan.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public double? Subtotal { get; set; }

    /// <summary>
    /// Subtotal display amount of the proposed plan.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Tax amount of the proposed plan.
    /// </summary>
    [JsonPropertyName("tax")]
    public double? Tax { get; set; }

    /// <summary>
    /// Tax display amount of the proposed plan.
    /// </summary>
    [JsonPropertyName("taxDisplay")]
    public string? TaxDisplay { get; set; }

    /// <summary>
    /// Total amount of the proposed plan.
    /// </summary>
    [JsonPropertyName("total")]
    public double? Total { get; set; }

    /// <summary>
    /// Total display amount of the proposed plan.
    /// </summary>
    [JsonPropertyName("totalDisplay")]
    public string? TotalDisplay { get; set; }

    /// <summary>
    /// Tax percentage of the proposed plan.
    /// </summary>
    [JsonPropertyName("taxPercent")]
    public double? TaxPercent { get; set; }

    /// <summary>
    /// Tax percentage display of the proposed plan.
    /// </summary>
    [JsonPropertyName("taxPercentDisplay")]
    public string? TaxPercentDisplay { get; set; }

    /// <summary>
    /// Start date of the period in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("periodStartDate")]
    public long? PeriodStartDate { get; set; }

    /// <summary>
    /// Start date of the period in human-readable format.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplay")]
    public string? PeriodStartDateDisplay { get; set; }

    /// <summary>
    /// Start date of the period in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplayISO8601")]
    public string? PeriodStartDateDisplayIso8601 { get; set; }

    /// <summary>
    /// End date of the period in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("periodEndDate")]
    public long? PeriodEndDate { get; set; }

    /// <summary>
    /// End date of the period in human-readable format.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplay")]
    public string? PeriodEndDateDisplay { get; set; }

    /// <summary>
    /// End date of the period in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplayISO8601")]
    public string? PeriodEndDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Number of utilized proration days.
    /// </summary>
    [JsonPropertyName("prorationUtilizedDays")]
    public int? ProrationUtilizedDays { get; set; }

    /// <summary>
    /// Number of remaining proration days.
    /// </summary>
    [JsonPropertyName("prorationRemainingDays")]
    public int? ProrationRemainingDays { get; set; }

    /// <summary>
    /// Total number of proration days.
    /// </summary>
    [JsonPropertyName("prorationTotalDays")]
    public int? ProrationTotalDays { get; set; }

    /// <summary>
    /// Prorated item charge amount.
    /// </summary>
    [JsonPropertyName("proratedItemCharge")]
    public double? ProratedItemCharge { get; set; }

    /// <summary>
    /// Prorated item charge display amount.
    /// </summary>
    [JsonPropertyName("proratedItemChargeDisplay")]
    public string? ProratedItemChargeDisplay { get; set; }

    /// <summary>
    /// Prorated item credit amount.
    /// </summary>
    [JsonPropertyName("proratedItemCredit")]
    public double? ProratedItemCredit { get; set; }

    /// <summary>
    /// Prorated item credit display amount.
    /// </summary>
    [JsonPropertyName("proratedItemCreditDisplay")]
    public string? ProratedItemCreditDisplay { get; set; }

    /// <summary>
    /// Prorated item subtotal amount.
    /// </summary>
    [JsonPropertyName("proratedItemSubtotal")]
    public double? ProratedItemSubtotal { get; set; }

    /// <summary>
    /// Prorated item subtotal display amount.
    /// </summary>
    [JsonPropertyName("proratedItemSubtotalDisplay")]
    public string? ProratedItemSubtotalDisplay { get; set; }

    /// <summary>
    /// Prorated item tax amount.
    /// </summary>
    [JsonPropertyName("proratedItemTax")]
    public double? ProratedItemTax { get; set; }

    /// <summary>
    /// Prorated item tax display amount.
    /// </summary>
    [JsonPropertyName("proratedItemTaxDisplay")]
    public string? ProratedItemTaxDisplay { get; set; }

    /// <summary>
    /// Prorated item total amount.
    /// </summary>
    [JsonPropertyName("proratedItemTotal")]
    public double? ProratedItemTotal { get; set; }

    /// <summary>
    /// Prorated item total display amount.
    /// </summary>
    [JsonPropertyName("proratedItemTotalDisplay")]
    public string? ProratedItemTotalDisplay { get; set; }

    /// <summary>
    /// List of add-ons.
    /// </summary>
    [JsonPropertyName("addons")]
    public IEnumerable<ProformaInvoiceResponseItemsProposedPlanAddonsItem>? Addons { get; set; }

    /// <summary>
    /// Subtotal amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionSubtotal")]
    public double? SubscriptionSubtotal { get; set; }

    /// <summary>
    /// Subtotal display amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionSubtotalDisplay")]
    public string? SubscriptionSubtotalDisplay { get; set; }

    /// <summary>
    /// Tax amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionTax")]
    public double? SubscriptionTax { get; set; }

    /// <summary>
    /// Tax display amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionTaxDisplay")]
    public string? SubscriptionTaxDisplay { get; set; }

    /// <summary>
    /// Total amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionTotal")]
    public double? SubscriptionTotal { get; set; }

    /// <summary>
    /// Total display amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionTotalDisplay")]
    public string? SubscriptionTotalDisplay { get; set; }

    /// <summary>
    /// Prorated charge amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionProratedCharge")]
    public double? SubscriptionProratedCharge { get; set; }

    /// <summary>
    /// Prorated charge display amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionProratedChargeDisplay")]
    public string? SubscriptionProratedChargeDisplay { get; set; }

    /// <summary>
    /// Prorated credit amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionProratedCredit")]
    public double? SubscriptionProratedCredit { get; set; }

    /// <summary>
    /// Prorated credit display amount of the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionProratedCreditDisplay")]
    public string? SubscriptionProratedCreditDisplay { get; set; }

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

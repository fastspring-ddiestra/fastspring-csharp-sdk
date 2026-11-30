using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Snapshot of the pricing plan for estimation.
/// </summary>
[Serializable]
public record PlanSnapshot : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Display name of the product/plan.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// Product path ID.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Frequency of the billing cycle.
    /// </summary>
    [JsonPropertyName("billingFrequency")]
    public string? BillingFrequency { get; set; }

    /// <summary>
    /// Unit price of the product.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// Formatted unit price.
    /// </summary>
    [JsonPropertyName("priceDisplay")]
    public string? PriceDisplay { get; set; }

    /// <summary>
    /// Discount amount applied.
    /// </summary>
    [JsonPropertyName("discount")]
    public double? Discount { get; set; }

    /// <summary>
    /// Formatted discount amount.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// Quantity of the product.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Subtotal before tax.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public double? Subtotal { get; set; }

    /// <summary>
    /// Formatted subtotal.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Tax amount.
    /// </summary>
    [JsonPropertyName("tax")]
    public double? Tax { get; set; }

    /// <summary>
    /// Formatted tax amount.
    /// </summary>
    [JsonPropertyName("taxDisplay")]
    public string? TaxDisplay { get; set; }

    /// <summary>
    /// Total amount including tax.
    /// </summary>
    [JsonPropertyName("total")]
    public double? Total { get; set; }

    /// <summary>
    /// Formatted total amount.
    /// </summary>
    [JsonPropertyName("totalDisplay")]
    public string? TotalDisplay { get; set; }

    /// <summary>
    /// Tax percentage applied.
    /// </summary>
    [JsonPropertyName("taxPercent")]
    public double? TaxPercent { get; set; }

    /// <summary>
    /// Formatted tax percentage.
    /// </summary>
    [JsonPropertyName("taxPercentDisplay")]
    public string? TaxPercentDisplay { get; set; }

    /// <summary>
    /// Timestamp of plan period start.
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
    /// Timestamp of plan period end.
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
    /// Number of days utilized in the proration.
    /// </summary>
    [JsonPropertyName("prorationUtilizedDays")]
    public int? ProrationUtilizedDays { get; set; }

    /// <summary>
    /// Number of days remaining in the proration.
    /// </summary>
    [JsonPropertyName("prorationRemainingDays")]
    public int? ProrationRemainingDays { get; set; }

    /// <summary>
    /// Total days in the proration period.
    /// </summary>
    [JsonPropertyName("prorationTotalDays")]
    public int? ProrationTotalDays { get; set; }

    /// <summary>
    /// Charge amount for the prorated period.
    /// </summary>
    [JsonPropertyName("proratedItemCharge")]
    public double? ProratedItemCharge { get; set; }

    /// <summary>
    /// Formatted prorated charge.
    /// </summary>
    [JsonPropertyName("proratedItemChargeDisplay")]
    public string? ProratedItemChargeDisplay { get; set; }

    /// <summary>
    /// Credit amount for the prorated period.
    /// </summary>
    [JsonPropertyName("proratedItemCredit")]
    public double? ProratedItemCredit { get; set; }

    /// <summary>
    /// Formatted prorated credit.
    /// </summary>
    [JsonPropertyName("proratedItemCreditDisplay")]
    public string? ProratedItemCreditDisplay { get; set; }

    /// <summary>
    /// Subtotal of proration adjustments.
    /// </summary>
    [JsonPropertyName("proratedItemSubtotal")]
    public double? ProratedItemSubtotal { get; set; }

    /// <summary>
    /// Formatted proration subtotal.
    /// </summary>
    [JsonPropertyName("proratedItemSubtotalDisplay")]
    public string? ProratedItemSubtotalDisplay { get; set; }

    /// <summary>
    /// Tax on the prorated amount.
    /// </summary>
    [JsonPropertyName("proratedItemTax")]
    public double? ProratedItemTax { get; set; }

    /// <summary>
    /// Formatted proration tax.
    /// </summary>
    [JsonPropertyName("proratedItemTaxDisplay")]
    public string? ProratedItemTaxDisplay { get; set; }

    /// <summary>
    /// Total prorated amount.
    /// </summary>
    [JsonPropertyName("proratedItemTotal")]
    public double? ProratedItemTotal { get; set; }

    /// <summary>
    /// Formatted total prorated amount.
    /// </summary>
    [JsonPropertyName("proratedItemTotalDisplay")]
    public string? ProratedItemTotalDisplay { get; set; }

    /// <summary>
    /// List of add-ons included in the plan.
    /// </summary>
    [JsonPropertyName("addons")]
    public IEnumerable<AddonSnapshot>? Addons { get; set; }

    /// <summary>
    /// Subscription subtotal.
    /// </summary>
    [JsonPropertyName("subscriptionSubtotal")]
    public double? SubscriptionSubtotal { get; set; }

    /// <summary>
    /// Formatted subscription subtotal.
    /// </summary>
    [JsonPropertyName("subscriptionSubtotalDisplay")]
    public string? SubscriptionSubtotalDisplay { get; set; }

    /// <summary>
    /// Subscription tax.
    /// </summary>
    [JsonPropertyName("subscriptionTax")]
    public double? SubscriptionTax { get; set; }

    /// <summary>
    /// Formatted subscription tax.
    /// </summary>
    [JsonPropertyName("subscriptionTaxDisplay")]
    public string? SubscriptionTaxDisplay { get; set; }

    /// <summary>
    /// Subscription total.
    /// </summary>
    [JsonPropertyName("subscriptionTotal")]
    public double? SubscriptionTotal { get; set; }

    /// <summary>
    /// Formatted subscription total.
    /// </summary>
    [JsonPropertyName("subscriptionTotalDisplay")]
    public string? SubscriptionTotalDisplay { get; set; }

    /// <summary>
    /// Credit amount for subscription proration.
    /// </summary>
    [JsonPropertyName("subscriptionProratedCredit")]
    public double? SubscriptionProratedCredit { get; set; }

    /// <summary>
    /// Formatted credit amount.
    /// </summary>
    [JsonPropertyName("subscriptionProratedCreditDisplay")]
    public string? SubscriptionProratedCreditDisplay { get; set; }

    /// <summary>
    /// Charge amount for subscription proration.
    /// </summary>
    [JsonPropertyName("subscriptionProratedCharge")]
    public double? SubscriptionProratedCharge { get; set; }

    /// <summary>
    /// Formatted charge amount.
    /// </summary>
    [JsonPropertyName("subscriptionProratedChargeDisplay")]
    public string? SubscriptionProratedChargeDisplay { get; set; }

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

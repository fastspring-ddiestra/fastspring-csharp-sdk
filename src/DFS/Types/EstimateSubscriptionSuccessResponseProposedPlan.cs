using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details of the proposed subscription plan.
/// </summary>
[Serializable]
public record EstimateSubscriptionSuccessResponseProposedPlan : IJsonOnDeserialized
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
    /// Product identifier of the proposed plan.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Frequency of billing for the proposed plan.
    /// </summary>
    [JsonPropertyName("billingFrequency")]
    public string? BillingFrequency { get; set; }

    /// <summary>
    /// Price of the proposed plan.
    /// </summary>
    [JsonPropertyName("price")]
    public float? Price { get; set; }

    /// <summary>
    /// Human-readable format of the price.
    /// </summary>
    [JsonPropertyName("priceDisplay")]
    public string? PriceDisplay { get; set; }

    /// <summary>
    /// Total discount applied to the proposed plan.
    /// </summary>
    [JsonPropertyName("discount")]
    public float? Discount { get; set; }

    /// <summary>
    /// Human-readable format of the discount.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// Detailed discount information for the proposed plan.
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<DiscountAddOn>? Discounts { get; set; }

    /// <summary>
    /// Quantity of the proposed plan.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Subtotal amount for the proposed plan.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public float? Subtotal { get; set; }

    /// <summary>
    /// Human-readable format of the subtotal.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Tax amount for the proposed plan.
    /// </summary>
    [JsonPropertyName("tax")]
    public float? Tax { get; set; }

    /// <summary>
    /// Human-readable format of the tax.
    /// </summary>
    [JsonPropertyName("taxDisplay")]
    public string? TaxDisplay { get; set; }

    /// <summary>
    /// Total amount for the proposed plan.
    /// </summary>
    [JsonPropertyName("total")]
    public float? Total { get; set; }

    /// <summary>
    /// Human-readable format of the total.
    /// </summary>
    [JsonPropertyName("totalDisplay")]
    public string? TotalDisplay { get; set; }

    /// <summary>
    /// Tax percentage applied to the proposed plan.
    /// </summary>
    [JsonPropertyName("taxPercent")]
    public float? TaxPercent { get; set; }

    /// <summary>
    /// Human-readable format of the tax percentage.
    /// </summary>
    [JsonPropertyName("taxPercentDisplay")]
    public string? TaxPercentDisplay { get; set; }

    /// <summary>
    /// Start date of the proposed plan period in epoch milliseconds.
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
    /// End date of the proposed plan period in epoch milliseconds.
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
    /// Prorated charge amount.
    /// </summary>
    [JsonPropertyName("proratedItemCharge")]
    public float? ProratedItemCharge { get; set; }

    /// <summary>
    /// Human-readable format of the prorated charge.
    /// </summary>
    [JsonPropertyName("proratedItemChargeDisplay")]
    public string? ProratedItemChargeDisplay { get; set; }

    /// <summary>
    /// Prorated credit amount.
    /// </summary>
    [JsonPropertyName("proratedItemCredit")]
    public float? ProratedItemCredit { get; set; }

    /// <summary>
    /// Human-readable format of the prorated credit.
    /// </summary>
    [JsonPropertyName("proratedItemCreditDisplay")]
    public string? ProratedItemCreditDisplay { get; set; }

    /// <summary>
    /// Subtotal amount for the prorated items.
    /// </summary>
    [JsonPropertyName("proratedItemSubtotal")]
    public float? ProratedItemSubtotal { get; set; }

    /// <summary>
    /// Human-readable format of the prorated subtotal.
    /// </summary>
    [JsonPropertyName("proratedItemSubtotalDisplay")]
    public string? ProratedItemSubtotalDisplay { get; set; }

    /// <summary>
    /// Prorated tax amount.
    /// </summary>
    [JsonPropertyName("proratedItemTax")]
    public float? ProratedItemTax { get; set; }

    /// <summary>
    /// Human-readable format of the prorated tax.
    /// </summary>
    [JsonPropertyName("proratedItemTaxDisplay")]
    public string? ProratedItemTaxDisplay { get; set; }

    /// <summary>
    /// Total prorated amount.
    /// </summary>
    [JsonPropertyName("proratedItemTotal")]
    public float? ProratedItemTotal { get; set; }

    /// <summary>
    /// Human-readable format of the total prorated amount.
    /// </summary>
    [JsonPropertyName("proratedItemTotalDisplay")]
    public string? ProratedItemTotalDisplay { get; set; }

    /// <summary>
    /// Add-ons included in the plan.
    /// </summary>
    [JsonPropertyName("addons")]
    public IEnumerable<EstimateSubscriptionSuccessResponseProposedPlanAddonsItem>? Addons { get; set; }

    /// <summary>
    /// Subtotal amount for the proposed subscription.
    /// </summary>
    [JsonPropertyName("subscriptionSubtotal")]
    public float? SubscriptionSubtotal { get; set; }

    /// <summary>
    /// Human-readable format of the subscription subtotal.
    /// </summary>
    [JsonPropertyName("subscriptionSubtotalDisplay")]
    public string? SubscriptionSubtotalDisplay { get; set; }

    /// <summary>
    /// Tax amount for the proposed subscription.
    /// </summary>
    [JsonPropertyName("subscriptionTax")]
    public float? SubscriptionTax { get; set; }

    /// <summary>
    /// Human-readable format of the subscription tax.
    /// </summary>
    [JsonPropertyName("subscriptionTaxDisplay")]
    public string? SubscriptionTaxDisplay { get; set; }

    /// <summary>
    /// Total amount for the proposed subscription.
    /// </summary>
    [JsonPropertyName("subscriptionTotal")]
    public float? SubscriptionTotal { get; set; }

    /// <summary>
    /// Human-readable format of the subscription total.
    /// </summary>
    [JsonPropertyName("subscriptionTotalDisplay")]
    public string? SubscriptionTotalDisplay { get; set; }

    /// <summary>
    /// Prorated charge for the proposed subscription.
    /// </summary>
    [JsonPropertyName("subscriptionProratedCharge")]
    public float? SubscriptionProratedCharge { get; set; }

    /// <summary>
    /// Human-readable format of the prorated charge.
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

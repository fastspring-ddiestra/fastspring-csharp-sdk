using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemItemsItemPriceDetailPlansItemPricesItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Product path for pricing context.
    /// </summary>
    [JsonPropertyName("path")]
    public string? Path { get; set; }

    /// <summary>
    /// Displayed list price per unit.
    /// </summary>
    [JsonPropertyName("showUnitListPrice")]
    public double? ShowUnitListPrice { get; set; }

    /// <summary>
    /// Displayed net price per unit.
    /// </summary>
    [JsonPropertyName("showUnitNetPrice")]
    public double? ShowUnitNetPrice { get; set; }

    /// <summary>
    /// Displayed extended net price for all units.
    /// </summary>
    [JsonPropertyName("showExtendedNetPrice")]
    public double? ShowExtendedNetPrice { get; set; }

    /// <summary>
    /// Displayed extended list price.
    /// </summary>
    [JsonPropertyName("showExtendedListPrice")]
    public double? ShowExtendedListPrice { get; set; }

    /// <summary>
    /// Displayed discount amount per unit.
    /// </summary>
    [JsonPropertyName("showUnitDiscountAmount")]
    public double? ShowUnitDiscountAmount { get; set; }

    /// <summary>
    /// Displayed total discount across all units.
    /// </summary>
    [JsonPropertyName("showExtendedDiscountAmount")]
    public double? ShowExtendedDiscountAmount { get; set; }

    /// <summary>
    /// Displayed total extended taxes.
    /// </summary>
    [JsonPropertyName("showExtendedTaxes")]
    public double? ShowExtendedTaxes { get; set; }

    /// <summary>
    /// Displayed tax percentage.
    /// </summary>
    [JsonPropertyName("showTaxPercent")]
    public double? ShowTaxPercent { get; set; }

    /// <summary>
    /// Per-unit list price if this item is a subscription.
    /// </summary>
    [JsonPropertyName("subscriptionUnitListPrice")]
    public double? SubscriptionUnitListPrice { get; set; }

    /// <summary>
    /// Extended net price for the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionExtendedNetPrice")]
    public double? SubscriptionExtendedNetPrice { get; set; }

    /// <summary>
    /// Discount amount per subscription unit.
    /// </summary>
    [JsonPropertyName("subscriptionUnitDiscountAmount")]
    public double? SubscriptionUnitDiscountAmount { get; set; }

    /// <summary>
    /// Tax mode for the subscription (NET or GROSS).
    /// </summary>
    [JsonPropertyName("subscriptionTaxMode")]
    public string? SubscriptionTaxMode { get; set; }

    /// <summary>
    /// Raw list price per unit in base currency.
    /// </summary>
    [JsonPropertyName("unitListPrice")]
    public double? UnitListPrice { get; set; }

    /// <summary>
    /// Net price per unit in base currency.
    /// </summary>
    [JsonPropertyName("unitNetPrice")]
    public double? UnitNetPrice { get; set; }

    /// <summary>
    /// Discount amount per unit in base currency.
    /// </summary>
    [JsonPropertyName("unitDiscountAmount")]
    public double? UnitDiscountAmount { get; set; }

    /// <summary>
    /// Extended list price for all units.
    /// </summary>
    [JsonPropertyName("extendedListPrice")]
    public double? ExtendedListPrice { get; set; }

    /// <summary>
    /// Extended net price for all units.
    /// </summary>
    [JsonPropertyName("extendedNetPrice")]
    public double? ExtendedNetPrice { get; set; }

    /// <summary>
    /// Extended total discount across all units.
    /// </summary>
    [JsonPropertyName("extendedDiscountAmount")]
    public double? ExtendedDiscountAmount { get; set; }

    /// <summary>
    /// Per-unit list price with tax included.
    /// </summary>
    [JsonPropertyName("withTaxUnitListPrice")]
    public double? WithTaxUnitListPrice { get; set; }

    /// <summary>
    /// Per-unit net price with tax included.
    /// </summary>
    [JsonPropertyName("withTaxUnitNetPrice")]
    public double? WithTaxUnitNetPrice { get; set; }

    /// <summary>
    /// Discount per unit, tax included.
    /// </summary>
    [JsonPropertyName("withTaxUnitDiscountAmount")]
    public double? WithTaxUnitDiscountAmount { get; set; }

    /// <summary>
    /// Extended list price with tax included.
    /// </summary>
    [JsonPropertyName("withTaxExtendedListPrice")]
    public double? WithTaxExtendedListPrice { get; set; }

    /// <summary>
    /// Extended net price with tax included.
    /// </summary>
    [JsonPropertyName("withTaxExtendedNetPrice")]
    public double? WithTaxExtendedNetPrice { get; set; }

    /// <summary>
    /// Extended discount amount with tax included.
    /// </summary>
    [JsonPropertyName("withTaxExtendedDiscountAmount")]
    public double? WithTaxExtendedDiscountAmount { get; set; }

    /// <summary>
    /// List price per unit without tax.
    /// </summary>
    [JsonPropertyName("withoutTaxUnitListPrice")]
    public double? WithoutTaxUnitListPrice { get; set; }

    /// <summary>
    /// Net price per unit without tax.
    /// </summary>
    [JsonPropertyName("withoutTaxUnitNetPrice")]
    public double? WithoutTaxUnitNetPrice { get; set; }

    /// <summary>
    /// Discount per unit without tax.
    /// </summary>
    [JsonPropertyName("withoutTaxUnitDiscountAmount")]
    public double? WithoutTaxUnitDiscountAmount { get; set; }

    /// <summary>
    /// Extended list price without tax.
    /// </summary>
    [JsonPropertyName("withoutTaxExtendedListPrice")]
    public double? WithoutTaxExtendedListPrice { get; set; }

    /// <summary>
    /// Extended net price without tax.
    /// </summary>
    [JsonPropertyName("withoutTaxExtendedNetPrice")]
    public double? WithoutTaxExtendedNetPrice { get; set; }

    /// <summary>
    /// Extended discount amount without tax.
    /// </summary>
    [JsonPropertyName("withoutTaxExtendedDiscountAmount")]
    public double? WithoutTaxExtendedDiscountAmount { get; set; }

    /// <summary>
    /// Percentage discount applied to this item.
    /// </summary>
    [JsonPropertyName("discountPercent")]
    public double? DiscountPercent { get; set; }

    /// <summary>
    /// Product discount per unit, tax included.
    /// </summary>
    [JsonPropertyName("withTaxUnitProductDiscount")]
    public double? WithTaxUnitProductDiscount { get; set; }

    /// <summary>
    /// Extended product discount with tax.
    /// </summary>
    [JsonPropertyName("withTaxExtendedProductDiscount")]
    public double? WithTaxExtendedProductDiscount { get; set; }

    /// <summary>
    /// Product discount per unit without tax.
    /// </summary>
    [JsonPropertyName("withoutTaxUnitProductDiscount")]
    public double? WithoutTaxUnitProductDiscount { get; set; }

    /// <summary>
    /// Extended product discount without tax.
    /// </summary>
    [JsonPropertyName("withoutTaxExtendedProductDiscount")]
    public double? WithoutTaxExtendedProductDiscount { get; set; }

    /// <summary>
    /// Discount percent specific to the product.
    /// </summary>
    [JsonPropertyName("productDiscountPercent")]
    public double? ProductDiscountPercent { get; set; }

    /// <summary>
    /// Rounded net unit price without tax.
    /// </summary>
    [JsonPropertyName("roundedWithoutTaxUnitNetPrice")]
    public double? RoundedWithoutTaxUnitNetPrice { get; set; }

    /// <summary>
    /// Rounded extended net price without tax.
    /// </summary>
    [JsonPropertyName("roundedWithoutTaxExtendedNetPrice")]
    public double? RoundedWithoutTaxExtendedNetPrice { get; set; }

    /// <summary>
    /// Rounded extended taxes.
    /// </summary>
    [JsonPropertyName("roundedExtendedTaxes")]
    public double? RoundedExtendedTaxes { get; set; }

    /// <summary>
    /// Rounded net price with tax included.
    /// </summary>
    [JsonPropertyName("roundedWithTaxExtendedNetPrice")]
    public double? RoundedWithTaxExtendedNetPrice { get; set; }

    /// <summary>
    /// Tax per unit.
    /// </summary>
    [JsonPropertyName("unitTaxes")]
    public double? UnitTaxes { get; set; }

    /// <summary>
    /// Extended total taxes.
    /// </summary>
    [JsonPropertyName("extendedTaxes")]
    public double? ExtendedTaxes { get; set; }

    /// <summary>
    /// Tax percentage.
    /// </summary>
    [JsonPropertyName("taxPercent")]
    public double? TaxPercent { get; set; }

    /// <summary>
    /// Source or original list price.
    /// </summary>
    [JsonPropertyName("sourceListPrice")]
    public double? SourceListPrice { get; set; }

    /// <summary>
    /// Currency code used by the source price.
    /// </summary>
    [JsonPropertyName("sourceCurrency")]
    public string? SourceCurrency { get; set; }

    /// <summary>
    /// Unique identifier for this price line.
    /// </summary>
    [JsonPropertyName("lineNumber")]
    public string? LineNumber { get; set; }

    /// <summary>
    /// Withholding amount in base currency.
    /// </summary>
    [JsonPropertyName("withholdingAmount")]
    public double? WithholdingAmount { get; set; }

    /// <summary>
    /// Withholding amount in USD, if different.
    /// </summary>
    [JsonPropertyName("withholdingAmountUSD")]
    public double? WithholdingAmountUsd { get; set; }

    /// <summary>
    /// Array of pricing rules applied.
    /// </summary>
    [JsonPropertyName("rules")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemItemsItemPriceDetailPlansItemPricesItemRulesItem>? Rules { get; set; }

    /// <summary>
    /// Final tax mode determined by the plan.
    /// </summary>
    [JsonPropertyName("effectiveTaxMode")]
    public string? EffectiveTaxMode { get; set; }

    /// <summary>
    /// Indicates if date limits were enforced.
    /// </summary>
    [JsonPropertyName("dateLimitsEnabled")]
    public bool? DateLimitsEnabled { get; set; }

    /// <summary>
    /// Array of discount tier objects for this plan.
    /// </summary>
    [JsonPropertyName("discountTiers")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemItemsItemPriceDetailPlansItemPricesItemDiscountTiersItem>? DiscountTiers { get; set; }

    /// <summary>
    /// Discounts applied at the plan level.
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<DiscountApplied>? Discounts { get; set; }

    /// <summary>
    /// Extended net price (store currency) with tax.
    /// </summary>
    [JsonPropertyName("withTaxStoreCurrencyExtendedNetPrice")]
    public double? WithTaxStoreCurrencyExtendedNetPrice { get; set; }

    /// <summary>
    /// Extended net price in USD with tax.
    /// </summary>
    [JsonPropertyName("withTaxUSDExtendedNetPrice")]
    public double? WithTaxUsdExtendedNetPrice { get; set; }

    /// <summary>
    /// Code representing the tax classification.
    /// </summary>
    [JsonPropertyName("taxCode")]
    public string? TaxCode { get; set; }

    /// <summary>
    /// Format or category of tax (e.g., "DIGITAL_ONLY").
    /// </summary>
    [JsonPropertyName("taxFormat")]
    public string? TaxFormat { get; set; }

    /// <summary>
    /// Renewal policy for the pricing plan (e.g., "auto").
    /// </summary>
    [JsonPropertyName("pricingPlanRenew")]
    public string? PricingPlanRenew { get; set; }

    /// <summary>
    /// Indicates if a custom price was used.
    /// </summary>
    [JsonPropertyName("customPrice")]
    public bool? CustomPrice { get; set; }

    /// <summary>
    /// Indicates if the trial period is paid.
    /// </summary>
    [JsonPropertyName("paidTrial")]
    public bool? PaidTrial { get; set; }

    /// <summary>
    /// Whether payment is required for the plan.
    /// </summary>
    [JsonPropertyName("paymentRequired")]
    public bool? PaymentRequired { get; set; }

    /// <summary>
    /// Indicates if reactivation is allowed.
    /// </summary>
    [JsonPropertyName("reactivationEnabled")]
    public bool? ReactivationEnabled { get; set; }

    /// <summary>
    /// Days before a reactivation link expires.
    /// </summary>
    [JsonPropertyName("reactivationExpirationDays")]
    public int? ReactivationExpirationDays { get; set; }

    /// <summary>
    /// Per-unit amount exempted from tax.
    /// </summary>
    [JsonPropertyName("taxExemptedUnitAmount")]
    public double? TaxExemptedUnitAmount { get; set; }

    /// <summary>
    /// Extended total amount exempted from tax.
    /// </summary>
    [JsonPropertyName("taxExemptedExtendedAmount")]
    public double? TaxExemptedExtendedAmount { get; set; }

    /// <summary>
    /// Net price per unit when not tax-exempt.
    /// </summary>
    [JsonPropertyName("withoutTaxExemptionUnitNetPrice")]
    public double? WithoutTaxExemptionUnitNetPrice { get; set; }

    /// <summary>
    /// List price per unit when not tax-exempt.
    /// </summary>
    [JsonPropertyName("withoutTaxExemptionUnitListPrice")]
    public double? WithoutTaxExemptionUnitListPrice { get; set; }

    /// <summary>
    /// Quantity used in pricing calculations.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Path for applying the discount, if any.
    /// </summary>
    [JsonPropertyName("discountPath")]
    public string? DiscountPath { get; set; }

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

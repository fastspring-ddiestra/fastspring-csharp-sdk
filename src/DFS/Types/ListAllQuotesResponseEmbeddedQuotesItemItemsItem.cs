using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemItemsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Product identifier or name.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Custom key-value pairs set on this quote item. Returns `null` when no attributes were set.
    /// </summary>
    [JsonPropertyName("attributes")]
    public Dictionary<string, string?>? Attributes { get; set; }

    /// <summary>
    /// Indicates if the price is custom.
    /// </summary>
    [JsonPropertyName("customPrice")]
    public bool? CustomPrice { get; set; }

    /// <summary>
    /// Display name for the product.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// Image filename or URL, if applicable.
    /// </summary>
    [JsonPropertyName("image")]
    public string? Image { get; set; }

    /// <summary>
    /// Number of intervals (e.g., for a subscription).
    /// </summary>
    [JsonPropertyName("intervalCount")]
    public string? IntervalCount { get; set; }

    /// <summary>
    /// Billing period for the product (e.g., Monthly).
    /// </summary>
    [JsonPropertyName("period")]
    public string? Period { get; set; }

    /// <summary>
    /// Number of days in the billing period.
    /// </summary>
    [JsonPropertyName("periodDays")]
    public string? PeriodDays { get; set; }

    /// <summary>
    /// Quantity of the product.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Array of product(s) into which this item can renew.
    /// </summary>
    [JsonPropertyName("renewIntoProducts")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemItemsItemRenewIntoProductsItem>? RenewIntoProducts { get; set; }

    /// <summary>
    /// Tax details for this item.
    /// </summary>
    [JsonPropertyName("taxes")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemItemsItemTaxesItem>? Taxes { get; set; }

    /// <summary>
    /// Number of trial days, if applicable.
    /// </summary>
    [JsonPropertyName("trialDays")]
    public int? TrialDays { get; set; }

    /// <summary>
    /// Indicates if the item is a subscription.
    /// </summary>
    [JsonPropertyName("subscription")]
    public bool? Subscription { get; set; }

    /// <summary>
    /// Trial price per unit, if applicable.
    /// </summary>
    [JsonPropertyName("unitTrialPrice")]
    public double? UnitTrialPrice { get; set; }

    /// <summary>
    /// Trial price without tax, if any.
    /// </summary>
    [JsonPropertyName("trialPriceWithoutTax")]
    public double? TrialPriceWithoutTax { get; set; }

    /// <summary>
    /// Extended price for the trial, if any.
    /// </summary>
    [JsonPropertyName("trialExtendedPrice")]
    public double? TrialExtendedPrice { get; set; }

    /// <summary>
    /// Extended trial price without tax.
    /// </summary>
    [JsonPropertyName("trialExtendedPriceWithoutTax")]
    public double? TrialExtendedPriceWithoutTax { get; set; }

    /// <summary>
    /// Tax per unit during trial.
    /// </summary>
    [JsonPropertyName("trialUnitTax")]
    public double? TrialUnitTax { get; set; }

    /// <summary>
    /// Extended trial tax, if any.
    /// </summary>
    [JsonPropertyName("trialExtendedTax")]
    public double? TrialExtendedTax { get; set; }

    /// <summary>
    /// Driver or source reference, if any.
    /// </summary>
    [JsonPropertyName("driver")]
    public string? Driver { get; set; }

    /// <summary>
    /// Additional type info.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// Discount per unit from a coupon.
    /// </summary>
    [JsonPropertyName("unitCouponDiscount")]
    public double? UnitCouponDiscount { get; set; }

    /// <summary>
    /// Display format of coupon discount per unit.
    /// </summary>
    [JsonPropertyName("unitCouponDiscountDisplay")]
    public string? UnitCouponDiscountDisplay { get; set; }

    /// <summary>
    /// Coupon discount in the payout currency.
    /// </summary>
    [JsonPropertyName("unitCouponDiscountInPayoutCurrency")]
    public double? UnitCouponDiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of the coupon discount in payout currency.
    /// </summary>
    [JsonPropertyName("unitCouponDiscountInPayoutCurrencyDisplay")]
    public string? UnitCouponDiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Amount of discount per unit in base currency.
    /// </summary>
    [JsonPropertyName("unitDiscount")]
    public double? UnitDiscount { get; set; }

    /// <summary>
    /// Per-unit discount before tax.
    /// </summary>
    [JsonPropertyName("unitDiscountWithoutTax")]
    public double? UnitDiscountWithoutTax { get; set; }

    /// <summary>
    /// Formatted display of the discount per unit.
    /// </summary>
    [JsonPropertyName("unitDiscountDisplay")]
    public string? UnitDiscountDisplay { get; set; }

    /// <summary>
    /// Per-unit discount in payout currency.
    /// </summary>
    [JsonPropertyName("unitDiscountInPayoutCurrency")]
    public double? UnitDiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of the discount in payout currency.
    /// </summary>
    [JsonPropertyName("unitDiscountInPayoutCurrencyDisplay")]
    public string? UnitDiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// List price per unit in the base currency.
    /// </summary>
    [JsonPropertyName("unitListPrice")]
    public double? UnitListPrice { get; set; }

    /// <summary>
    /// Formatted display of the list price per unit in base currency.
    /// </summary>
    [JsonPropertyName("unitListPriceDisplay")]
    public string? UnitListPriceDisplay { get; set; }

    /// <summary>
    /// Per-unit list price in payout currency.
    /// </summary>
    [JsonPropertyName("unitListPriceInPayoutCurrency")]
    public double? UnitListPriceInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the list price in payout currency.
    /// </summary>
    [JsonPropertyName("unitListPriceInPayoutCurrencyDisplay")]
    public string? UnitListPriceInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Final price per unit in base currency.
    /// </summary>
    [JsonPropertyName("unitPrice")]
    public double? UnitPrice { get; set; }

    /// <summary>
    /// Formatted display of the final unit price.
    /// </summary>
    [JsonPropertyName("unitPriceDisplay")]
    public string? UnitPriceDisplay { get; set; }

    /// <summary>
    /// Final price per unit in the payout currency.
    /// </summary>
    [JsonPropertyName("unitPriceInPayoutCurrency")]
    public double? UnitPriceInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the final unit price in payout currency.
    /// </summary>
    [JsonPropertyName("unitPriceInPayoutCurrencyDisplay")]
    public string? UnitPriceInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Final unit price without tax.
    /// </summary>
    [JsonPropertyName("unitPriceWithoutTax")]
    public double? UnitPriceWithoutTax { get; set; }

    /// <summary>
    /// Formatted display of the unit price without tax.
    /// </summary>
    [JsonPropertyName("unitPriceWithoutTaxDisplay")]
    public string? UnitPriceWithoutTaxDisplay { get; set; }

    /// <summary>
    /// Original list price per unit before tax.
    /// </summary>
    [JsonPropertyName("unitListPriceWithoutTax")]
    public double? UnitListPriceWithoutTax { get; set; }

    /// <summary>
    /// Formatted display of the list price before tax.
    /// </summary>
    [JsonPropertyName("unitListPriceWithoutTaxDisplay")]
    public string? UnitListPriceWithoutTaxDisplay { get; set; }

    /// <summary>
    /// Gross mode option, if applicable.
    /// </summary>
    [JsonPropertyName("grossModeOption")]
    public string? GrossModeOption { get; set; }

    /// <summary>
    /// Whether tax is NET or GROSS for this item.
    /// </summary>
    [JsonPropertyName("taxMode")]
    public string? TaxMode { get; set; }

    /// <summary>
    /// Detailed breakdown of the item's pricing.
    /// </summary>
    [JsonPropertyName("priceDetail")]
    public ListAllQuotesResponseEmbeddedQuotesItemItemsItemPriceDetail? PriceDetail { get; set; }

    /// <summary>
    /// Determines how quantity changes are handled.
    /// </summary>
    [JsonPropertyName("quantityBehavior")]
    public string? QuantityBehavior { get; set; }

    /// <summary>
    /// Default quantity if none is specified.
    /// </summary>
    [JsonPropertyName("quantityDefault")]
    public int? QuantityDefault { get; set; }

    /// <summary>
    /// Number of intervals the discount remains valid.
    /// </summary>
    [JsonPropertyName("discountDuration")]
    public int? DiscountDuration { get; set; }

    /// <summary>
    /// Cancellation policy (e.g., AFTER_LAST_NOTIFICATION).
    /// </summary>
    [JsonPropertyName("cancellationChoice")]
    public string? CancellationChoice { get; set; }

    /// <summary>
    /// Whether a new subscription term should begin.
    /// </summary>
    [JsonPropertyName("startNewTerm")]
    public bool? StartNewTerm { get; set; }

    /// <summary>
    /// Indicates if subscription cancellation is disabled.
    /// </summary>
    [JsonPropertyName("subscriptionCancelDisabled")]
    public bool? SubscriptionCancelDisabled { get; set; }

    /// <summary>
    /// Notification rules for different events.
    /// </summary>
    [JsonPropertyName("notifications")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemItemsItemNotificationsItem>? Notifications { get; set; }

    /// <summary>
    /// Localized display and summary of the product.
    /// </summary>
    [JsonPropertyName("productDescriptions")]
    public ListAllQuotesResponseEmbeddedQuotesItemItemsItemProductDescriptions? ProductDescriptions { get; set; }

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

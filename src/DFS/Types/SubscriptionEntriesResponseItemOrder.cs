using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details about the order associated with the subscription.
/// </summary>
[Serializable]
public record SubscriptionEntriesResponseItemOrder : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the order.
    /// </summary>
    [JsonPropertyName("order")]
    public string? Order { get; set; }

    /// <summary>
    /// Another identifier for the order.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Order reference number.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; set; }

    /// <summary>
    /// Reference for the buyer, if provided.
    /// </summary>
    [JsonPropertyName("buyerReference")]
    public string? BuyerReference { get; set; }

    /// <summary>
    /// IP address of the buyer.
    /// </summary>
    [JsonPropertyName("ipAddress")]
    public string? IpAddress { get; set; }

    /// <summary>
    /// Indicates if the order is completed.
    /// </summary>
    [JsonPropertyName("completed")]
    public bool? Completed { get; set; }

    /// <summary>
    /// Timestamp of the last change.
    /// </summary>
    [JsonPropertyName("changed")]
    public long? Changed { get; set; }

    /// <summary>
    /// Value of the timestamp of the last change.
    /// </summary>
    [JsonPropertyName("changedValue")]
    public long? ChangedValue { get; set; }

    /// <summary>
    /// Timestamp in seconds of the last change.
    /// </summary>
    [JsonPropertyName("changedInSeconds")]
    public long? ChangedInSeconds { get; set; }

    /// <summary>
    /// Human-readable display of the change date.
    /// </summary>
    [JsonPropertyName("changedDisplay")]
    public string? ChangedDisplay { get; set; }

    /// <summary>
    /// ISO 8601 format of the change date.
    /// </summary>
    [JsonPropertyName("changedDisplayISO8601")]
    public DateOnly? ChangedDisplayIso8601 { get; set; }

    /// <summary>
    /// Email-enhanced display of the change date.
    /// </summary>
    [JsonPropertyName("changedDisplayEmailEnhancements")]
    public string? ChangedDisplayEmailEnhancements { get; set; }

    /// <summary>
    /// Enhanced display of the change date with time.
    /// </summary>
    [JsonPropertyName("changedDisplayEmailEnhancementsWithTime")]
    public string? ChangedDisplayEmailEnhancementsWithTime { get; set; }

    /// <summary>
    /// Language code for the order.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Indicates if the order is live.
    /// </summary>
    [JsonPropertyName("live")]
    public bool? Live { get; set; }

    /// <summary>
    /// Currency used in the order.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Payout currency used in the order.
    /// </summary>
    [JsonPropertyName("payoutCurrency")]
    public string? PayoutCurrency { get; set; }

    /// <summary>
    /// Quote identifier for the order.
    /// </summary>
    [JsonPropertyName("quote")]
    public string? Quote { get; set; }

    /// <summary>
    /// URL to the invoice of the order.
    /// </summary>
    [JsonPropertyName("invoiceUrl")]
    public string? InvoiceUrl { get; set; }

    /// <summary>
    /// Identifier for the site associated with the order.
    /// </summary>
    [JsonPropertyName("siteId")]
    public string? SiteId { get; set; }

    /// <summary>
    /// Identifier for the account associated with the order.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// Total amount for the order.
    /// </summary>
    [JsonPropertyName("total")]
    public float? Total { get; set; }

    /// <summary>
    /// Display of the total amount in currency format.
    /// </summary>
    [JsonPropertyName("totalDisplay")]
    public string? TotalDisplay { get; set; }

    /// <summary>
    /// Total amount in payout currency.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrency")]
    public float? TotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Display of the total in payout currency format.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrencyDisplay")]
    public string? TotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Tax applied to the order.
    /// </summary>
    [JsonPropertyName("tax")]
    public float? Tax { get; set; }

    /// <summary>
    /// Tax amount in currency format.
    /// </summary>
    [JsonPropertyName("taxDisplay")]
    public string? TaxDisplay { get; set; }

    /// <summary>
    /// Tax in payout currency.
    /// </summary>
    [JsonPropertyName("taxInPayoutCurrency")]
    public float? TaxInPayoutCurrency { get; set; }

    /// <summary>
    /// Display of tax in payout currency format.
    /// </summary>
    [JsonPropertyName("taxInPayoutCurrencyDisplay")]
    public string? TaxInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Subtotal of the order before tax and discounts.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public float? Subtotal { get; set; }

    /// <summary>
    /// Subtotal in currency format.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Subtotal in payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrency")]
    public float? SubtotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Display of the subtotal in payout currency format.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrencyDisplay")]
    public string? SubtotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Discount applied to the order.
    /// </summary>
    [JsonPropertyName("discount")]
    public float? Discount { get; set; }

    /// <summary>
    /// Display of the discount in currency format.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// Discount in payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrency")]
    public float? DiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Display of the discount in payout currency format.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrencyDisplay")]
    public string? DiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Discount including tax.
    /// </summary>
    [JsonPropertyName("discountWithTax")]
    public float? DiscountWithTax { get; set; }

    /// <summary>
    /// Display of the discount with tax in currency format.
    /// </summary>
    [JsonPropertyName("discountWithTaxDisplay")]
    public string? DiscountWithTaxDisplay { get; set; }

    /// <summary>
    /// Discount with tax in payout currency.
    /// </summary>
    [JsonPropertyName("discountWithTaxInPayoutCurrency")]
    public float? DiscountWithTaxInPayoutCurrency { get; set; }

    /// <summary>
    /// Display of discount with tax in payout currency.
    /// </summary>
    [JsonPropertyName("discountWithTaxInPayoutCurrencyDisplay")]
    public string? DiscountWithTaxInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Descriptor shown on billing statements.
    /// </summary>
    [JsonPropertyName("billDescriptor")]
    public string? BillDescriptor { get; set; }

    /// <summary>
    /// Payment details for the order.
    /// </summary>
    [JsonPropertyName("payment")]
    public SubscriptionEntriesResponseItemOrderPayment? Payment { get; set; }

    /// <summary>
    /// Customer details associated with the order.
    /// </summary>
    [JsonPropertyName("customer")]
    public SubscriptionEntriesResponseItemOrderCustomer? Customer { get; set; }

    /// <summary>
    /// Billing address of the customer.
    /// </summary>
    [JsonPropertyName("address")]
    public SubscriptionEntriesResponseItemOrderAddress? Address { get; set; }

    /// <summary>
    /// List of recipients associated with the order.
    /// </summary>
    [JsonPropertyName("recipients")]
    public IEnumerable<SubscriptionEntriesResponseItemOrderRecipientsItem>? Recipients { get; set; }

    /// <summary>
    /// Notes or comments associated with the order.
    /// </summary>
    [JsonPropertyName("notes")]
    public IEnumerable<string>? Notes { get; set; }

    /// <summary>
    /// List of items in the order.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<SubscriptionEntriesResponseItemOrderItemsItem>? Items { get; set; }

    /// <summary>
    /// List of returns associated with the order.
    /// </summary>
    [JsonPropertyName("returns")]
    public IEnumerable<SubscriptionEntriesResponseItemOrderReturnsItem>? Returns { get; set; }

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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record GetOrdersById : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique order ID.
    /// </summary>
    [JsonPropertyName("order")]
    public string? Order { get; set; }

    /// <summary>
    /// Unique ID, same as order ID.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// External reference number.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; set; }

    /// <summary>
    /// Purchase order number used as a reference for the buyer.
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
    /// Timestamp in milliseconds of last change.
    /// </summary>
    [JsonPropertyName("changed")]
    public long? Changed { get; set; }

    /// <summary>
    /// Unix timestamp in milliseconds for the changed value.
    /// </summary>
    [JsonPropertyName("changedValue")]
    public long? ChangedValue { get; set; }

    /// <summary>
    /// Unix timestamp in seconds indicating the last change.
    /// </summary>
    [JsonPropertyName("changedInSeconds")]
    public long? ChangedInSeconds { get; set; }

    /// <summary>
    /// Human-readable date format.
    /// </summary>
    [JsonPropertyName("changedDisplay")]
    public string? ChangedDisplay { get; set; }

    /// <summary>
    /// Date in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("changedDisplayISO8601")]
    public DateOnly? ChangedDisplayIso8601 { get; set; }

    /// <summary>
    /// Date in a format commonly used in emails.
    /// </summary>
    [JsonPropertyName("changedDisplayEmailEnhancements")]
    public string? ChangedDisplayEmailEnhancements { get; set; }

    /// <summary>
    /// Date and time in a format commonly used in emails.
    /// </summary>
    [JsonPropertyName("changedDisplayEmailEnhancementsWithTime")]
    public string? ChangedDisplayEmailEnhancementsWithTime { get; set; }

    /// <summary>
    /// Two-letter language code (<see href="https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes">ISO 639</see>) of the order language.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Indicates if the order is a live order or a test order; 'true' indicates a live order and 'false' indicates a test order.
    /// </summary>
    [JsonPropertyName("live")]
    public bool? Live { get; set; }

    /// <summary>
    /// Three-letter currency code (<see href="https://en.wikipedia.org/wiki/ISO_4217">ISO 4217</see>) used in the order.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Currency used for payouts.
    /// </summary>
    [JsonPropertyName("payoutCurrency")]
    public string? PayoutCurrency { get; set; }

    /// <summary>
    /// Sales estimate or proposal associated with the order. If no quote is applicable, this property returns a 'null' value.
    /// </summary>
    [JsonPropertyName("quote")]
    public string? Quote { get; set; }

    /// <summary>
    /// URL of the associated invoice.
    /// </summary>
    [JsonPropertyName("invoiceUrl")]
    public string? InvoiceUrl { get; set; }

    /// <summary>
    /// Payment method used (e.g., creditcard, paypal, amazon, wire)
    /// </summary>
    [JsonPropertyName("paymentMethodType")]
    public string? PaymentMethodType { get; set; }

    /// <summary>
    /// Date the order was last modified
    /// </summary>
    [JsonPropertyName("changedDate")]
    public DateTime? ChangedDate { get; set; }

    /// <summary>
    /// Human-readable changed date
    /// </summary>
    [JsonPropertyName("changedDateDisplay")]
    public string? ChangedDateDisplay { get; set; }

    /// <summary>
    /// Changed date as epoch milliseconds
    /// </summary>
    [JsonPropertyName("changedDateValue")]
    public long? ChangedDateValue { get; set; }

    /// <summary>
    /// Last four digits of payment card. Contains payment info.
    /// </summary>
    [JsonPropertyName("lastFourDigits")]
    public string? LastFourDigits { get; set; }

    /// <summary>
    /// Email associated with payment method (e.g., PayPal email). Contains PII.
    /// </summary>
    [JsonPropertyName("paymentMethodEmail")]
    public string? PaymentMethodEmail { get; set; }

    /// <summary>
    /// Formatted total discount for display
    /// </summary>
    [JsonPropertyName("discountTotalDisplay")]
    public string? DiscountTotalDisplay { get; set; }

    /// <summary>
    /// FastSpring-generated customer site or storefront ID.
    /// </summary>
    [JsonPropertyName("siteId")]
    public string? SiteId { get; set; }

    /// <summary>
    /// FastSpring-generated customer account ID.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// Total amount of the order.
    /// </summary>
    [JsonPropertyName("total")]
    public float? Total { get; set; }

    /// <summary>
    /// Display format of the total amount.
    /// </summary>
    [JsonPropertyName("totalDisplay")]
    public string? TotalDisplay { get; set; }

    /// <summary>
    /// Total amount of the order in the payout currency.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrency")]
    public float? TotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of the total amount in the payout currency.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrencyDisplay")]
    public string? TotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Tax amount.
    /// </summary>
    [JsonPropertyName("tax")]
    public float? Tax { get; set; }

    /// <summary>
    /// Display format of the tax amount.
    /// </summary>
    [JsonPropertyName("taxDisplay")]
    public string? TaxDisplay { get; set; }

    /// <summary>
    /// Tax amount of the order in the payout currency.
    /// </summary>
    [JsonPropertyName("taxInPayoutCurrency")]
    public float? TaxInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of the tax amount in the payout currency.
    /// </summary>
    [JsonPropertyName("taxInPayoutCurrencyDisplay")]
    public string? TaxInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Subtotal amount of the order.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public float? Subtotal { get; set; }

    /// <summary>
    /// Display format of the subtotal amount.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Subtotal amount of the order in the payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrency")]
    public float? SubtotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of the subtotal amount in the payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrencyDisplay")]
    public string? SubtotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total amount of all discounts associated with the order. This displays in the currency associated with the subscription instance.
    /// </summary>
    [JsonPropertyName("discount")]
    public float? Discount { get; set; }

    /// <summary>
    /// Total amount of all discounts associated with the order, formatted for display in the associated currency.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// Total amount of all discounts associated with the order, in your disbursement currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrency")]
    public float? DiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Total amount of all discounts associated with the order, formatted for display in your FastSpring disbursements currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrencyDisplay")]
    public string? DiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Discount amount, including tax.
    /// </summary>
    [JsonPropertyName("discountWithTax")]
    public float? DiscountWithTax { get; set; }

    /// <summary>
    /// Discount amount including tax, formatted for display in the transaction's currency.
    /// </summary>
    [JsonPropertyName("discountWithTaxDisplay")]
    public string? DiscountWithTaxDisplay { get; set; }

    /// <summary>
    /// Discount amount including tax, in the currency of your FastSpring disbursements.
    /// </summary>
    [JsonPropertyName("discountWithTaxInPayoutCurrency")]
    public float? DiscountWithTaxInPayoutCurrency { get; set; }

    /// <summary>
    /// Discount amount including tax, formatted for display in the currency of your FastSpring disbursements.
    /// </summary>
    [JsonPropertyName("discountWithTaxInPayoutCurrencyDisplay")]
    public string? DiscountWithTaxInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// The description information sent to the payment account for display on the customer's statement.
    /// </summary>
    [JsonPropertyName("billDescriptor")]
    public string? BillDescriptor { get; set; }

    /// <summary>
    /// Details about the transaction's payment method.
    /// </summary>
    [JsonPropertyName("payment")]
    public GetOrdersByIdPayment? Payment { get; set; }

    [JsonPropertyName("customer")]
    public GetOrdersByIdCustomer? Customer { get; set; }

    /// <summary>
    /// Address information associated with the order.
    /// </summary>
    [JsonPropertyName("address")]
    public GetOrdersByIdAddress? Address { get; set; }

    /// <summary>
    /// Customer and gift recipient information. This differs from customer and address information on gift purchases.
    /// </summary>
    [JsonPropertyName("recipients")]
    public IEnumerable<GetOrdersByIdRecipientsItem>? Recipients { get; set; }

    /// <summary>
    /// Internal order notes. You can add notes within the app.
    /// </summary>
    [JsonPropertyName("notes")]
    public IEnumerable<GetOrdersByIdNotesItem>? Notes { get; set; }

    /// <summary>
    /// List of items in the order.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<GetOrdersByIdItemsItem>? Items { get; set; }

    /// <summary>
    /// The action performed by the API.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// The result of the action (e.g., success or error).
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

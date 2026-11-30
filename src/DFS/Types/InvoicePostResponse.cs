using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Full response returned when retrieving or creating an invoice.
/// </summary>
[Serializable]
public record InvoicePostResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the invoice.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// ID of the transaction that created the invoice.
    /// </summary>
    [JsonPropertyName("acquisitionTransactionId")]
    public string? AcquisitionTransactionId { get; set; }

    /// <summary>
    /// Name of the company or user issuing the invoice.
    /// </summary>
    [JsonPropertyName("companyName")]
    public string? CompanyName { get; set; }

    /// <summary>
    /// Date and time when the invoice was created. **Known API bug:** the create response returns a malformed value with no seconds field and no time zone (for example `2026-11-25T10:55:981`, minutes followed by milliseconds), so it is typed as a plain string instead of `date-time`.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public string? CreatedOn { get; set; }

    /// <summary>
    /// ISO 4217 currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Invoice due date.
    /// </summary>
    [JsonPropertyName("dueDate")]
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// List of invoice line items.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<InvoiceItem>? Items { get; set; }

    [JsonPropertyName("status")]
    public InvoiceStatus? Status { get; set; }

    /// <summary>
    /// Language used for invoice content.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Secure token to view the invoice.
    /// </summary>
    [JsonPropertyName("invoiceSecret")]
    public string? InvoiceSecret { get; set; }

    [JsonPropertyName("invoiceType")]
    public InvoiceType? InvoiceType { get; set; }

    /// <summary>
    /// External reference for the order.
    /// </summary>
    [JsonPropertyName("orderReference")]
    public string? OrderReference { get; set; }

    [JsonPropertyName("paymentReceiver")]
    public Contact? PaymentReceiver { get; set; }

    [JsonPropertyName("paymentReceiverAddress")]
    public Address? PaymentReceiverAddress { get; set; }

    [JsonPropertyName("purchaser")]
    public Contact? Purchaser { get; set; }

    [JsonPropertyName("purchaserAddress")]
    public Address? PurchaserAddress { get; set; }

    [JsonPropertyName("purchaserOrganization")]
    public Organization? PurchaserOrganization { get; set; }

    [JsonPropertyName("receiver")]
    public Contact? Receiver { get; set; }

    [JsonPropertyName("receiverAddress")]
    public Address? ReceiverAddress { get; set; }

    [JsonPropertyName("receiverOrganization")]
    public Organization? ReceiverOrganization { get; set; }

    /// <summary>
    /// Total shipping cost.
    /// </summary>
    [JsonPropertyName("shippingTotal")]
    public double? ShippingTotal { get; set; }

    /// <summary>
    /// Subtotal amount before tax and discounts.
    /// </summary>
    [JsonPropertyName("subTotal")]
    public double? SubTotal { get; set; }

    /// <summary>
    /// FastSpring site ID.
    /// </summary>
    [JsonPropertyName("siteId")]
    public string? SiteId { get; set; }

    /// <summary>
    /// Tax rate applied to the invoice.
    /// </summary>
    [JsonPropertyName("taxRate")]
    public double? TaxRate { get; set; }

    /// <summary>
    /// Type of tax applied.
    /// </summary>
    [JsonPropertyName("taxType")]
    public string? TaxType { get; set; }

    /// <summary>
    /// Final order value after taxes and discounts.
    /// </summary>
    [JsonPropertyName("totalOrderValue")]
    public double? TotalOrderValue { get; set; }

    /// <summary>
    /// Total discounts applied to the invoice.
    /// </summary>
    [JsonPropertyName("totalDiscountValue")]
    public double? TotalDiscountValue { get; set; }

    /// <summary>
    /// Total tax applied to the invoice.
    /// </summary>
    [JsonPropertyName("totalTaxValue")]
    public double? TotalTaxValue { get; set; }

    /// <summary>
    /// Invoice version number.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// Invoice notes for internal or customer reference.
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    /// <summary>
    /// Web URL to view the invoice.
    /// </summary>
    [JsonPropertyName("paymentInvoiceWebLink")]
    public string? PaymentInvoiceWebLink { get; set; }

    /// <summary>
    /// Direct download URL for invoice PDF.
    /// </summary>
    [JsonPropertyName("paymentInvoicePdfLink")]
    public string? PaymentInvoicePdfLink { get; set; }

    /// <summary>
    /// Payable session link for this invoice. The session remains valid until the expiration date, calculated as the payment due date plus the configured grace period. After expiration, the link is no longer payable, and a new session must be generated.
    /// </summary>
    [JsonPropertyName("paymentInvoiceWebPayLink")]
    public string? PaymentInvoiceWebPayLink { get; set; }

    /// <summary>
    /// Currency used for invoice payment.
    /// </summary>
    [JsonPropertyName("paymentCurrencyCode")]
    public string? PaymentCurrencyCode { get; set; }

    /// <summary>
    /// Order reference used in payment flow.
    /// </summary>
    [JsonPropertyName("paymentOrderReference")]
    public string? PaymentOrderReference { get; set; }

    /// <summary>
    /// Business due date for the invoice. The invoice remains payable via the session until session expiration, which equals the payment due date plus the grace period. **Known API bug:** the API returns a malformed value with no seconds field and no time zone (for example `2026-11-17T00:00:000`, minutes followed by milliseconds), so it is typed as a plain string instead of `date-time`.
    /// </summary>
    [JsonPropertyName("paymentDueDate")]
    public string? PaymentDueDate { get; set; }

    [JsonPropertyName("paymentTotals")]
    public InvoiceTotals? PaymentTotals { get; set; }

    /// <summary>
    /// Stringified JSON metadata tags attached to the invoice at creation. Returned verbatim in the POST response.
    /// </summary>
    [JsonPropertyName("tagsJson")]
    public string? TagsJson { get; set; }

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

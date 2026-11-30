using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Full response returned when retrieving an existing invoice by ID.
/// </summary>
[Serializable]
public record InvoiceGetResponse : IJsonOnDeserialized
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
    /// Identifier of the acquisition transaction.
    /// </summary>
    [JsonPropertyName("acquisitionTransactionId")]
    public string? AcquisitionTransactionId { get; set; }

    /// <summary>
    /// ID of the return transaction, if applicable.
    /// </summary>
    [JsonPropertyName("acquisitionReturnTransactionId")]
    public string? AcquisitionReturnTransactionId { get; set; }

    /// <summary>
    /// Bank instructions for manual payment (if any).
    /// </summary>
    [JsonPropertyName("bankPaymentInstruction")]
    public string? BankPaymentInstruction { get; set; }

    /// <summary>
    /// Company that owns the invoice.
    /// </summary>
    [JsonPropertyName("companyName")]
    public string? CompanyName { get; set; }

    /// <summary>
    /// Timestamp of when the invoice was created. **Known API bug:** the API returns a malformed value with no seconds field and no time zone (for example `2026-11-17T15:37:882`, minutes followed by milliseconds), so it is typed as a plain string instead of `date-time`.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public string? CreatedOn { get; set; }

    /// <summary>
    /// ISO 4217 currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Optional reference code from the customer.
    /// </summary>
    [JsonPropertyName("customerReference")]
    public string? CustomerReference { get; set; }

    /// <summary>
    /// Due date for the invoice. **Known API bug:** the API returns a malformed value with no seconds field and no time zone (for example `2026-12-17T00:00:000`, minutes followed by milliseconds), so it is typed as a plain string instead of `date-time`.
    /// </summary>
    [JsonPropertyName("dueDate")]
    public string? DueDate { get; set; }

    /// <summary>
    /// EGUI number for tax compliance (if applicable).
    /// </summary>
    [JsonPropertyName("eguiNumber")]
    public string? EguiNumber { get; set; }

    /// <summary>
    /// List of items in the invoice.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<InvoiceItem>? Items { get; set; }

    [JsonPropertyName("status")]
    public InvoiceStatus? Status { get; set; }

    /// <summary>
    /// Language code used for the invoice.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// The type of order, if specified.
    /// </summary>
    [JsonPropertyName("invoiceOrderType")]
    public string? InvoiceOrderType { get; set; }

    /// <summary>
    /// Secure token for viewing the invoice.
    /// </summary>
    [JsonPropertyName("invoiceSecret")]
    public string? InvoiceSecret { get; set; }

    [JsonPropertyName("invoiceType")]
    public InvoiceType? InvoiceType { get; set; }

    /// <summary>
    /// Net terms in days, if defined.
    /// </summary>
    [JsonPropertyName("netTermsDays")]
    public int? NetTermsDays { get; set; }

    /// <summary>
    /// Indicates the invoice's approval mechanism.
    /// </summary>
    [JsonPropertyName("orderApprovalType")]
    public string? OrderApprovalType { get; set; }

    /// <summary>
    /// Indicates if the order is resumable.
    /// </summary>
    [JsonPropertyName("orderIsResumable")]
    public bool? OrderIsResumable { get; set; }

    /// <summary>
    /// Human-readable reference for the order.
    /// </summary>
    [JsonPropertyName("orderReference")]
    public string? OrderReference { get; set; }

    /// <summary>
    /// Date payment was received according to rfc3339 https://www.rfc-editor.org/rfc/rfc3339#section-5.6.
    /// </summary>
    [JsonPropertyName("paymentDate")]
    public DateTime? PaymentDate { get; set; }

    [JsonPropertyName("paymentReceiverAddress")]
    public Address? PaymentReceiverAddress { get; set; }

    [JsonPropertyName("paymentReceiver")]
    public Contact? PaymentReceiver { get; set; }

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
    /// List of any refunds applied to the invoice.
    /// </summary>
    [JsonPropertyName("refunds")]
    public IEnumerable<string>? Refunds { get; set; }

    /// <summary>
    /// Date a reminder was sent (if applicable).
    /// </summary>
    [JsonPropertyName("reminderDate")]
    public DateTime? ReminderDate { get; set; }

    /// <summary>
    /// Total shipping cost.
    /// </summary>
    [JsonPropertyName("shippingTotal")]
    public double? ShippingTotal { get; set; }

    /// <summary>
    /// Subtotal before tax and discounts.
    /// </summary>
    [JsonPropertyName("subTotal")]
    public double? SubTotal { get; set; }

    /// <summary>
    /// FastSpring site identifier.
    /// </summary>
    [JsonPropertyName("siteId")]
    public string? SiteId { get; set; }

    /// <summary>
    /// Main URL for the site.
    /// </summary>
    [JsonPropertyName("siteMainUrl")]
    public string? SiteMainUrl { get; set; }

    /// <summary>
    /// Support email address for the store.
    /// </summary>
    [JsonPropertyName("siteSupportEmail")]
    public string? SiteSupportEmail { get; set; }

    /// <summary>
    /// Tax exemption ID (if applicable).
    /// </summary>
    [JsonPropertyName("taxExemptionId")]
    public string? TaxExemptionId { get; set; }

    /// <summary>
    /// Tax rate applied to the invoice.
    /// </summary>
    [JsonPropertyName("taxRate")]
    public double? TaxRate { get; set; }

    /// <summary>
    /// Type of tax applied to the invoice.
    /// </summary>
    [JsonPropertyName("taxType")]
    public string? TaxType { get; set; }

    /// <summary>
    /// Final amount due for the order.
    /// </summary>
    [JsonPropertyName("totalOrderValue")]
    public double? TotalOrderValue { get; set; }

    /// <summary>
    /// Total discount amount.
    /// </summary>
    [JsonPropertyName("totalDiscountValue")]
    public double? TotalDiscountValue { get; set; }

    /// <summary>
    /// Total price before any discounting.
    /// </summary>
    [JsonPropertyName("totalListPriceValue")]
    public double? TotalListPriceValue { get; set; }

    /// <summary>
    /// Total tax amount applied.
    /// </summary>
    [JsonPropertyName("totalTaxValue")]
    public double? TotalTaxValue { get; set; }

    /// <summary>
    /// Timestamp for when the invoice was last updated.
    /// </summary>
    [JsonPropertyName("updatedOn")]
    public DateTime? UpdatedOn { get; set; }

    /// <summary>
    /// Version of the invoice schema.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// Freeform notes for the invoice.
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    /// <summary>
    /// Stringified JSON metadata tags attached to the invoice. Returned in GET responses if set at creation.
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

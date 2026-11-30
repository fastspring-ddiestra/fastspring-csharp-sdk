using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the quote.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Indicates if the quote was created by the buyer.
    /// </summary>
    [JsonPropertyName("buyerGenerated")]
    public bool? BuyerGenerated { get; set; }

    /// <summary>
    /// Determines whether notes should be copied to the invoice.
    /// </summary>
    [JsonPropertyName("copyNotesToInvoice")]
    public bool? CopyNotesToInvoice { get; set; }

    /// <summary>
    /// Coupon code applied to the quote, if any.
    /// </summary>
    [JsonPropertyName("coupon")]
    public string? Coupon { get; set; }

    /// <summary>
    /// Timestamp when the quote was created.
    /// </summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; set; }

    /// <summary>
    /// Information about the user who created this quote.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public ListAllQuotesResponseEmbeddedQuotesItemCreatedBy? CreatedBy { get; set; }

    /// <summary>
    /// Currency code used in the quote.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Discount amount in base currency.
    /// </summary>
    [JsonPropertyName("discount")]
    public double? Discount { get; set; }

    /// <summary>
    /// Formatted display of the discount in base currency.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// Discount amount in the payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrency")]
    public double? DiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the discount in the payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrencyDisplay")]
    public string? DiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Timestamp when the quote expires.
    /// </summary>
    [JsonPropertyName("expires")]
    public DateTime? Expires { get; set; }

    /// <summary>
    /// Number of days until the quote expires.
    /// </summary>
    [JsonPropertyName("expirationDateDays")]
    public int? ExpirationDateDays { get; set; }

    /// <summary>
    /// Defines when the quote is fulfilled (e.g., ON_PAYMENT).
    /// </summary>
    [JsonPropertyName("fulfillmentTerm")]
    public ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm? FulfillmentTerm { get; set; }

    /// <summary>
    /// Array of items included in the quote.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemItemsItem>? Items { get; set; }

    /// <summary>
    /// Name or label for the quote.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Additional notes for the quote.
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    /// <summary>
    /// Number of days for net payment terms.
    /// </summary>
    [JsonPropertyName("netTermsDays")]
    public int? NetTermsDays { get; set; }

    /// <summary>
    /// URL to view or manage the quote.
    /// </summary>
    [JsonPropertyName("quoteUrl")]
    public string? QuoteUrl { get; set; }

    /// <summary>
    /// Recipient information for the quote.
    /// </summary>
    [JsonPropertyName("recipient")]
    public ListAllQuotesResponseEmbeddedQuotesItemRecipient? Recipient { get; set; }

    /// <summary>
    /// Address of the quote recipient.
    /// </summary>
    [JsonPropertyName("recipientAddress")]
    public ListAllQuotesResponseEmbeddedQuotesItemRecipientAddress? RecipientAddress { get; set; }

    /// <summary>
    /// Identifier of the site associated with this quote.
    /// </summary>
    [JsonPropertyName("siteId")]
    public string? SiteId { get; set; }

    /// <summary>
    /// Current status of the quote.
    /// </summary>
    [JsonPropertyName("status")]
    public ListAllQuotesResponseEmbeddedQuotesItemStatus? Status { get; set; }

    /// <summary>
    /// Array of objects describing status transitions.
    /// </summary>
    [JsonPropertyName("statusHistory")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemStatusHistoryItem>? StatusHistory { get; set; }

    /// <summary>
    /// Subtotal in base currency before discounts and tax.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public double? Subtotal { get; set; }

    /// <summary>
    /// Formatted display of the subtotal.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Subtotal in the payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrency")]
    public double? SubtotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the subtotal in the payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrencyDisplay")]
    public string? SubtotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Array of tag objects associated with the quote.
    /// </summary>
    [JsonPropertyName("tags")]
    public IEnumerable<ListAllQuotesResponseEmbeddedQuotesItemTagsItem>? Tags { get; set; }

    /// <summary>
    /// Total tax amount in base currency.
    /// </summary>
    [JsonPropertyName("tax")]
    public double? Tax { get; set; }

    /// <summary>
    /// Tax rate applied, if any.
    /// </summary>
    [JsonPropertyName("taxRate")]
    public double? TaxRate { get; set; }

    /// <summary>
    /// Type of tax applied (e.g., TAX, VAT).
    /// </summary>
    [JsonPropertyName("taxType")]
    public string? TaxType { get; set; }

    /// <summary>
    /// Final total in base currency, after discounts/tax.
    /// </summary>
    [JsonPropertyName("total")]
    public double? Total { get; set; }

    /// <summary>
    /// Formatted display of the total amount.
    /// </summary>
    [JsonPropertyName("totalDisplay")]
    public string? TotalDisplay { get; set; }

    /// <summary>
    /// Total in the payout currency.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrency")]
    public double? TotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the total in payout currency.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrencyDisplay")]
    public string? TotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Timestamp when the quote was last updated.
    /// </summary>
    [JsonPropertyName("updated")]
    public DateTime? Updated { get; set; }

    /// <summary>
    /// Tax ID associated with the quote, if any.
    /// </summary>
    [JsonPropertyName("taxId")]
    public string? TaxId { get; set; }

    /// <summary>
    /// Source from which the quote was generated (e.g., MANAGER).
    /// </summary>
    [JsonPropertyName("source")]
    public string? Source { get; set; }

    /// <summary>
    /// IP address from which the quote was created or updated.
    /// </summary>
    [JsonPropertyName("sourceIP")]
    public string? SourceIp { get; set; }

    /// <summary>
    /// Reference to an associated order, if any.
    /// </summary>
    [JsonPropertyName("orderReference")]
    public string? OrderReference { get; set; }

    /// <summary>
    /// Indicates whether the quote uses gross tax.
    /// </summary>
    [JsonPropertyName("isGrossTax")]
    public bool? IsGrossTax { get; set; }

    /// <summary>
    /// Invoice ID associated with this quote, if any.
    /// </summary>
    [JsonPropertyName("invoiceId")]
    public string? InvoiceId { get; set; }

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

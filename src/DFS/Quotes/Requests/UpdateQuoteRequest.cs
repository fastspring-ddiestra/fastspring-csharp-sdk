using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record UpdateQuoteRequest
{
    /// <summary>
    /// A unique identifier for the quote.
    /// </summary>
    [JsonIgnore]
    public required string QuoteId { get; set; }

    /// <summary>
    /// Currency code used in the quote.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    /// <summary>
    /// Number of days until the quote expires.
    /// </summary>
    [JsonPropertyName("expirationDateDays")]
    public required int ExpirationDateDays { get; set; }

    /// <summary>
    /// Defines when the quote is fulfilled (e.g., ON_PAYMENT).
    /// </summary>
    [JsonPropertyName("fulfillmentTerm")]
    public required UpdateQuoteRequestFulfillmentTerm FulfillmentTerm { get; set; }

    /// <summary>
    /// Array of items included in the quote.
    /// **Note:** `PUT /quotes/{quote_id}` replaces the entire `items` array. Resend each item's complete `attributes` object on every update, or any attributes not included will be removed.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<UpdateQuoteRequestItemsItem> Items { get; set; } =
        new List<UpdateQuoteRequestItemsItem>();

    /// <summary>
    /// The name or label associated with the quote.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Recipient (contact) information for the quote.
    /// </summary>
    [JsonPropertyName("recipient")]
    public required UpdateQuoteRequestRecipient Recipient { get; set; }

    /// <summary>
    /// Address of the quote recipient.
    /// </summary>
    [JsonPropertyName("recipientAddress")]
    public required UpdateQuoteRequestRecipientAddress RecipientAddress { get; set; }

    /// <summary>
    /// Coupon code applied to the quote, if any.
    /// </summary>
    [JsonPropertyName("coupon")]
    public string? Coupon { get; set; }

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
    /// Current status of the quote.
    /// </summary>
    [JsonPropertyName("status")]
    public UpdateQuoteRequestStatus? Status { get; set; }

    /// <summary>
    /// Array of tag objects attached to the quote.
    /// </summary>
    [JsonPropertyName("tags")]
    public IEnumerable<UpdateQuoteRequestTagsItem>? Tags { get; set; }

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
    /// Identifier for the invoice associated with this quote, if any.
    /// </summary>
    [JsonPropertyName("invoiceId")]
    public string? InvoiceId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

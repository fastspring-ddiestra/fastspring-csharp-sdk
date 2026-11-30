using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record CreateQuoteRequest
{
    /// <summary>
    /// Array of items included in the quote.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<CreateQuoteRequestItemsItem> Items { get; set; } =
        new List<CreateQuoteRequestItemsItem>();

    /// <summary>
    /// The name or label associated with the quote.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Recipient (contact) information for the quote.
    /// </summary>
    [JsonPropertyName("recipient")]
    public required CreateQuoteRequestRecipient Recipient { get; set; }

    /// <summary>
    /// Address of the quote recipient.
    /// </summary>
    [JsonPropertyName("recipientAddress")]
    public required CreateQuoteRequestRecipientAddress RecipientAddress { get; set; }

    /// <summary>
    /// Coupon code applied to the quote, if any.
    /// </summary>
    [JsonPropertyName("coupon")]
    public string? Coupon { get; set; }

    /// <summary>
    /// Currency code used in the quote.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Number of days until the quote expires.
    /// </summary>
    [JsonPropertyName("expirationDateDays")]
    public int? ExpirationDateDays { get; set; }

    /// <summary>
    /// Defines when the quote is fulfilled (e.g., ON_PAYMENT).
    /// </summary>
    [JsonPropertyName("fulfillmentTerm")]
    public CreateQuoteRequestFulfillmentTerm? FulfillmentTerm { get; set; }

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
    /// Array of tag objects attached to the quote.
    /// </summary>
    [JsonPropertyName("tags")]
    public IEnumerable<CreateQuoteRequestTagsItem>? Tags { get; set; }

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

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

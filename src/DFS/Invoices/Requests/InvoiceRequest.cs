using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record InvoiceRequest
{
    /// <summary>
    /// ISO 4217 currency code used for the invoice.
    /// </summary>
    [JsonPropertyName("currencyCode")]
    public required string CurrencyCode { get; set; }

    /// <summary>
    /// Language/locale code for the invoice.
    /// </summary>
    [JsonPropertyName("languageCode")]
    public string? LanguageCode { get; set; }

    /// <summary>
    /// Whether to auto-convert the currency based on the buyer’s location.
    /// </summary>
    [JsonPropertyName("autoConvertPaymentCurrency")]
    public bool? AutoConvertPaymentCurrency { get; set; }

    /// <summary>
    /// Billing and delivery contact details for the invoice.
    /// </summary>
    [JsonPropertyName("contacts")]
    public IEnumerable<InvoiceRequestContactsItem> Contacts { get; set; } =
        new List<InvoiceRequestContactsItem>();

    /// <summary>
    /// When the invoice is due (ISO 8601 format).
    /// </summary>
    [JsonPropertyName("dueDate")]
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Optional non-structured note for internal or customer use.
    /// </summary>
    [JsonPropertyName("invoiceNote")]
    public string? InvoiceNote { get; set; }

    /// <summary>
    /// Line items (products/services) included in the invoice.
    /// </summary>
    [JsonPropertyName("invoiceItems")]
    public IEnumerable<InvoiceRequestInvoiceItemsItem> InvoiceItems { get; set; } =
        new List<InvoiceRequestInvoiceItemsItem>();

    /// <summary>
    /// Payment method to use. Common values include CARD, PAYPAL, WIRE, ACH. Refer to FastSpring dashboard for the full list of supported methods.
    /// </summary>
    [JsonPropertyName("paymentMethod")]
    public required string PaymentMethod { get; set; }

    /// <summary>
    /// Mode used to create the invoice (test or live).
    /// </summary>
    [JsonPropertyName("mode")]
    public required InvoiceRequestMode Mode { get; set; }

    /// <summary>
    /// Stringified JSON object of key-value pairs to attach as metadata to this invoice. Values may be strings or arrays of strings. Must be serialized as a JSON string (not a nested object). Stored on the invoice and returned in both POST and GET responses.
    /// </summary>
    [JsonPropertyName("tagsJson")]
    public string? TagsJson { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

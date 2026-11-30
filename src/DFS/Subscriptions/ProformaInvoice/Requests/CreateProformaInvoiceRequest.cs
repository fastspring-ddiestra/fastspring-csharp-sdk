using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[Serializable]
public record CreateProformaInvoiceRequest
{
    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required string Subscription { get; set; }

    /// <summary>
    /// The product identifier.
    /// </summary>
    [JsonPropertyName("product")]
    public required string Product { get; set; }

    /// <summary>
    /// Indicates whether the invoice should account for proration.
    ///
    /// If you set prorate to `false`, FastSpring generates a proforma invoice that reflects changes that will take effect at the next renewal date.
    ///
    /// If you set prorate to `true`, FastSpring generates a proforma invoice that reflects changes that will take effect immediately.
    ///
    /// Note: Prorated invoices are only valid for one day, as the amount adjusts daily based on the remaining time until the next renewal.
    /// </summary>
    [JsonPropertyName("prorate")]
    public required bool Prorate { get; set; }

    /// <summary>
    /// The new quantity for the subscription.
    /// </summary>
    [JsonPropertyName("quantity")]
    public required int Quantity { get; set; }

    /// <summary>
    /// The language code for the response.
    /// </summary>
    [JsonPropertyName("language")]
    public CreateProformaInvoiceRequestLanguage? Language { get; set; }

    [JsonPropertyName("pricing")]
    public CreateProformaInvoiceRequestPricing? Pricing { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

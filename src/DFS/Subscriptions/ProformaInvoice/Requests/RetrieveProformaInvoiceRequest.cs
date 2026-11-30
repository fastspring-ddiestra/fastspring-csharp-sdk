using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[Serializable]
public record RetrieveProformaInvoiceRequest
{
    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonIgnore]
    public required string SubscriptionId { get; set; }

    /// <summary>
    /// Specify the language for the proforma invoice content. If not provided, defaults to the subscription's language or 'en'.
    /// </summary>
    [JsonIgnore]
    public RetrieveProformaInvoiceRequestLang? Lang { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

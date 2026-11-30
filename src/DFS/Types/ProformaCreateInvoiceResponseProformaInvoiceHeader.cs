using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Header details of the proforma invoice.
/// </summary>
[Serializable]
public record ProformaCreateInvoiceResponseProformaInvoiceHeader : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Currency in which the proforma invoice was generated.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Timezone of the invoice generation.
    /// </summary>
    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    /// <summary>
    /// Language of the proforma invoice.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Message regarding the validity of the invoice.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    /// URL of the store logo, if available.
    /// </summary>
    [JsonPropertyName("logoUrl")]
    public string? LogoUrl { get; set; }

    /// <summary>
    /// Creation date of the proforma invoice in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("proFormaInvoiceCreationDate")]
    public long? ProFormaInvoiceCreationDate { get; set; }

    /// <summary>
    /// Creation date of the proforma invoice in human-readable format.
    /// </summary>
    [JsonPropertyName("proFormaInvoiceCreationDateDisplay")]
    public string? ProFormaInvoiceCreationDateDisplay { get; set; }

    /// <summary>
    /// Creation date of the proforma invoice in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("proFormaInvoiceCreationDateDisplayISO8601")]
    public string? ProFormaInvoiceCreationDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Expiration date of the proforma invoice in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("proFormaInvoiceExpirationDate")]
    public long? ProFormaInvoiceExpirationDate { get; set; }

    /// <summary>
    /// Expiration date of the proforma invoice in human-readable format.
    /// </summary>
    [JsonPropertyName("proFormaInvoiceExpirationDateDisplay")]
    public string? ProFormaInvoiceExpirationDateDisplay { get; set; }

    /// <summary>
    /// Expiration date of the proforma invoice in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("proFormaInvoiceExpirationDateDisplayISO8601")]
    public string? ProFormaInvoiceExpirationDateDisplayIso8601 { get; set; }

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

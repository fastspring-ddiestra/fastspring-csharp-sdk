using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ProformaCreateInvoiceResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Details of the generated proforma invoice.
    /// </summary>
    [JsonPropertyName("invoice")]
    public ProformaCreateInvoiceResponseInvoice? Invoice { get; set; }

    /// <summary>
    /// Header details of the proforma invoice.
    /// </summary>
    [JsonPropertyName("proformaInvoiceHeader")]
    public ProformaCreateInvoiceResponseProformaInvoiceHeader? ProformaInvoiceHeader { get; set; }

    /// <summary>
    /// Support contact details.
    /// </summary>
    [JsonPropertyName("supportContact")]
    public ProformaCreateInvoiceResponseSupportContact? SupportContact { get; set; }

    /// <summary>
    /// Merchant contact details.
    /// </summary>
    [JsonPropertyName("merchantContact")]
    public ProformaCreateInvoiceResponseMerchantContact? MerchantContact { get; set; }

    /// <summary>
    /// Co-term data if applicable.
    /// </summary>
    [JsonPropertyName("coTerm")]
    public ProformaCreateInvoiceResponseCoTerm? CoTerm { get; set; }

    /// <summary>
    /// Customer contact details.
    /// </summary>
    [JsonPropertyName("contact")]
    public ProformaCreateInvoiceResponseContact? Contact { get; set; }

    /// <summary>
    /// Details of the items in the proforma invoice.
    /// </summary>
    [JsonPropertyName("items")]
    public ProformaCreateInvoiceResponseItems? Items { get; set; }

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

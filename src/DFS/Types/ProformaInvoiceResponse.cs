using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ProformaInvoiceResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Header details of the proforma invoice.
    /// </summary>
    [JsonPropertyName("proformaInvoiceHeader")]
    public ProformaInvoiceResponseProformaInvoiceHeader? ProformaInvoiceHeader { get; set; }

    /// <summary>
    /// Support contact details.
    /// </summary>
    [JsonPropertyName("supportContact")]
    public ProformaInvoiceResponseSupportContact? SupportContact { get; set; }

    /// <summary>
    /// Merchant contact details.
    /// </summary>
    [JsonPropertyName("merchantContact")]
    public ProformaInvoiceResponseMerchantContact? MerchantContact { get; set; }

    /// <summary>
    /// Customer contact details.
    /// </summary>
    [JsonPropertyName("contact")]
    public ProformaInvoiceResponseContact? Contact { get; set; }

    /// <summary>
    /// Details of the items in the proforma invoice.
    /// </summary>
    [JsonPropertyName("items")]
    public ProformaInvoiceResponseItems? Items { get; set; }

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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record InvoiceRequestContactsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Role of the contact in the invoice.
    /// </summary>
    [JsonPropertyName("contactType")]
    public required InvoiceRequestContactsItemContactType ContactType { get; set; }

    [JsonPropertyName("contact")]
    public required InvoiceRequestContact Contact { get; set; }

    [JsonPropertyName("address")]
    public InvoiceRequestContactsItemAddress? Address { get; set; }

    /// <summary>
    /// Organization associated with the contact.
    /// </summary>
    [JsonPropertyName("organization")]
    public InvoiceRequestContactsItemOrganization? Organization { get; set; }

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

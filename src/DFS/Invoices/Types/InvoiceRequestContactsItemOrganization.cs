using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Organization associated with the contact.
/// </summary>
[Serializable]
public record InvoiceRequestContactsItemOrganization : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Legal name of the organization.
    /// </summary>
    [JsonPropertyName("organizationName")]
    public string? OrganizationName { get; set; }

    /// <summary>
    /// Type or classification of the organization.
    /// </summary>
    [JsonPropertyName("organizationType")]
    public string? OrganizationType { get; set; }

    /// <summary>
    /// Internal or external reference ID for the organization.
    /// </summary>
    [JsonPropertyName("organizationReference")]
    public string? OrganizationReference { get; set; }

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

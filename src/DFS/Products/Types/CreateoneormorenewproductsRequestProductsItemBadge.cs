using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// A term used to highlight the product's special status or importance, such as its ranking or recognition (e.g., "Best Value", "Editor's Choice").
/// </summary>
[Serializable]
public record CreateoneormorenewproductsRequestProductsItemBadge : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// A label or designation for the product in English to spotlight its special status.
    /// </summary>
    [JsonPropertyName("en")]
    public string? En { get; set; }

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

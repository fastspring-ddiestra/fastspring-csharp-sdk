using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Description details for the product.
/// </summary>
[Serializable]
public record GetProductsByPthProductsItemDescription : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// A brief summary of the product.
    /// </summary>
    [JsonPropertyName("summary")]
    public GetProductsByPthProductsItemDescriptionSummary? Summary { get; set; }

    /// <summary>
    /// A call to action related to the product, prompting the customer to take an action (e.g., purchase, learn more).
    /// </summary>
    [JsonPropertyName("action")]
    public GetProductsByPthProductsItemDescriptionAction? Action { get; set; }

    /// <summary>
    /// A full detailed description of the product, often used for more in-depth product information.
    /// </summary>
    [JsonPropertyName("full")]
    public GetProductsByPthProductsItemDescriptionFull? Full { get; set; }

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

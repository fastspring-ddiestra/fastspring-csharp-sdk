using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Fulfillment data for a specific item.
/// </summary>
[Serializable]
public record GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0 : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Fulfillment item name.
    /// </summary>
    [JsonPropertyName("fulfillment")]
    public string? Fulfillment { get; set; }

    /// <summary>
    /// The type of fulfillment.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Specifies if and when the fulfillment action will be applicable in a particular order.
    /// </summary>
    [JsonPropertyName("applicability")]
    public GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability? Applicability { get; set; }

    /// <summary>
    /// Fulfillment file name. The extension must match file specified in URL.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// External URL for the product file to be retrieved.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// The size of the product file.
    /// </summary>
    [JsonPropertyName("size")]
    public string? Size { get; set; }

    /// <summary>
    /// Behavior setting for the fulfillment.
    /// </summary>
    [JsonPropertyName("behavior")]
    public GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior? Behavior { get; set; }

    /// <summary>
    /// Previous fulfillments.
    /// </summary>
    [JsonPropertyName("previous")]
    public IEnumerable<string>? Previous { get; set; }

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

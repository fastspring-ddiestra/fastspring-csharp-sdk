using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Post-order instructions for the fulfillment, in different languages.
/// </summary>
[Serializable]
public record CreateoneormorenewproductsRequestProductsItemFulfillmentInstructions
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Fulfillment instructions in English, such as shipping or handling information.
    /// </summary>
    [JsonPropertyName("en")]
    public string? En { get; set; }

    /// <summary>
    /// Fulfillment instructions in Spanish.
    /// </summary>
    [JsonPropertyName("es")]
    public string? Es { get; set; }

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

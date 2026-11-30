using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details of fulfillment for the offer.
/// </summary>
[Serializable]
public record GetProductsByPthProductsItemFulfillments : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Fulfillment data for a specific item.
    /// </summary>
    [JsonPropertyName("sub-auto-addon_file_0")]
    public GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0? SubAutoAddonFile0 { get; set; }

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

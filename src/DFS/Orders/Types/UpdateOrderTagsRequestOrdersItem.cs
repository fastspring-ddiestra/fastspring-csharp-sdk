using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record UpdateOrderTagsRequestOrdersItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The order ID to be updated.
    /// </summary>
    [JsonPropertyName("order")]
    public required string Order { get; set; }

    [JsonPropertyName("tags")]
    public UpdateOrderTagsRequestOrdersItemTags? Tags { get; set; }

    [JsonPropertyName("items")]
    public IEnumerable<UpdateOrderTagsRequestOrdersItemItemsItem>? Items { get; set; }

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

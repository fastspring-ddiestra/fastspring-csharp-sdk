using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record UpdateOrderTagsRequestOrdersItemItemsItemAttributes : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The attribute to be added or updated.
    /// </summary>
    [JsonPropertyName("AttributeKey1")]
    public string? AttributeKey1 { get; set; }

    /// <summary>
    /// The attribute to be added or updated.
    /// </summary>
    [JsonPropertyName("AttributeKey2")]
    public string? AttributeKey2 { get; set; }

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

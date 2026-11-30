using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record UpdateOrderTagsRequestOrdersItemTags : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The order tag to be added or updated.
    /// </summary>
    [JsonPropertyName("TagKey1")]
    public string? TagKey1 { get; set; }

    /// <summary>
    /// The order tag to be added or updated.
    /// </summary>
    [JsonPropertyName("TagKey2")]
    public string? TagKey2 { get; set; }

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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record CreateOrUpdateProductsResponseProductsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The product identifier.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// The action performed on the product, `product.create` or `product.update`.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// The unique identifier of the product. Present when `action` is `product.create`.
    /// </summary>
    [JsonPropertyName("created.id")]
    public string? CreatedId { get; set; }

    /// <summary>
    /// The unique identifier of the product. Present when `action` is `product.update`.
    /// </summary>
    [JsonPropertyName("updated.id")]
    public string? UpdatedId { get; set; }

    /// <summary>
    /// The result of the action (e.g., success or error).
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; set; }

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

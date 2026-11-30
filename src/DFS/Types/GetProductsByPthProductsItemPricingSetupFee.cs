using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// One-time setup fee details.
/// </summary>
[Serializable]
public record GetProductsByPthProductsItemPricingSetupFee : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The price of the setup fee in different currencies.
    /// </summary>
    [JsonPropertyName("price")]
    public GetProductsByPthProductsItemPricingSetupFeePrice? Price { get; set; }

    /// <summary>
    /// Title for the setup fee.
    /// </summary>
    [JsonPropertyName("title")]
    public GetProductsByPthProductsItemPricingSetupFeeTitle? Title { get; set; }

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

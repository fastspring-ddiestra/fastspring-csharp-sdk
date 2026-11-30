using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// The price for the product in different currencies.
/// </summary>
[Serializable]
public record CreateoneormorenewproductsRequestProductsItemPricingPrice : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Price in USD.
    /// </summary>
    [JsonPropertyName("USD")]
    public required double Usd { get; set; }

    /// <summary>
    /// Price in EUR.
    /// </summary>
    [JsonPropertyName("EUR")]
    public double? Eur { get; set; }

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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// The price for the trial period in different currencies. This is mandatory if `paidTrial` is true.
/// </summary>
[Serializable]
public record CreateoneormorenewproductsRequestProductsItemPricingTrialPrice : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Trial price in USD.
    /// </summary>
    [JsonPropertyName("USD")]
    public double? Usd { get; set; }

    /// <summary>
    /// Trial price in EUR.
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

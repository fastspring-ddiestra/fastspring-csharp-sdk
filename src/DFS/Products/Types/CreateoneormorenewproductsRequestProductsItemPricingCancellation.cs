using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Cancellation details for the product pricing.
/// </summary>
[Serializable]
public record CreateoneormorenewproductsRequestProductsItemPricingCancellation : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The cancellation interval.
    /// </summary>
    [JsonPropertyName("interval")]
    public CreateoneormorenewproductsRequestProductsItemPricingCancellationInterval? Interval { get; set; }

    /// <summary>
    /// Length of the cancellation interval.
    /// </summary>
    [JsonPropertyName("intervalLength")]
    public int? IntervalLength { get; set; }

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

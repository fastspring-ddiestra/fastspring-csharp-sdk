using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record SubscriptionEntriesResponseItemOrderReturnsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Return identifier for the order.
    /// </summary>
    [JsonPropertyName("return")]
    public string? Return { get; set; }

    /// <summary>
    /// Amount returned.
    /// </summary>
    [JsonPropertyName("amount")]
    public float? Amount { get; set; }

    /// <summary>
    /// Amount returned displayed in currency format.
    /// </summary>
    [JsonPropertyName("amountDisplay")]
    public string? AmountDisplay { get; set; }

    /// <summary>
    /// Amount returned in payout currency.
    /// </summary>
    [JsonPropertyName("amountInPayoutCurrency")]
    public float? AmountInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of the amount in payout currency.
    /// </summary>
    [JsonPropertyName("amountInPayoutCurrencyDisplay")]
    public string? AmountInPayoutCurrencyDisplay { get; set; }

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

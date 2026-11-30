using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// The criteria used to group subscriptions (currency, interval, etc).
/// </summary>
[Serializable]
public record GroupingCriteria : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Allowed billing intervals.
    /// </summary>
    [JsonPropertyName("interval")]
    public IEnumerable<GroupingCriteriaIntervalItem>? Interval { get; set; }

    /// <summary>
    /// Allowed currencies.
    /// </summary>
    [JsonPropertyName("currency")]
    public IEnumerable<string>? Currency { get; set; }

    /// <summary>
    /// Allowed payment methods.
    /// </summary>
    [JsonPropertyName("paymentMethods")]
    public IEnumerable<GroupingCriteriaPaymentMethodsItem>? PaymentMethods { get; set; }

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

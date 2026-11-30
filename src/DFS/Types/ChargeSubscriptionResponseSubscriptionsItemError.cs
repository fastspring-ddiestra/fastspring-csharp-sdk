using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Present only when `result` is `error`.
/// </summary>
[Serializable]
public record ChargeSubscriptionResponseSubscriptionsItemError : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The decline reason.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    /// <summary>
    /// The detailed decline reason.
    /// </summary>
    [JsonPropertyName("reasonCodeMessage")]
    public string? ReasonCodeMessage { get; set; }

    /// <summary>
    /// Whether FastSpring will retry this charge later. `false` means it will not retry again.
    /// </summary>
    [JsonPropertyName("retry")]
    public bool? Retry { get; set; }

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

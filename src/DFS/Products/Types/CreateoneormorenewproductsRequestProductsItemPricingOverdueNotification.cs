using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Overdue notification settings.
/// </summary>
[Serializable]
public record CreateoneormorenewproductsRequestProductsItemPricingOverdueNotification
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Whether overdue notifications are enabled.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Interval for overdue notifications.
    /// </summary>
    [JsonPropertyName("interval")]
    public CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval? Interval { get; set; }

    /// <summary>
    /// Length of the overdue notification interval (e.g., 1 week).
    /// </summary>
    [JsonPropertyName("intervalLength")]
    public int? IntervalLength { get; set; }

    /// <summary>
    /// Total number of times an overdue notification will be sent over the interval length.
    /// </summary>
    [JsonPropertyName("amount")]
    public int? Amount { get; set; }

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

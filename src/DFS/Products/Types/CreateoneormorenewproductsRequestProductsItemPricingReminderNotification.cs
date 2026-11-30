using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Reminder notification settings.
/// </summary>
[Serializable]
public record CreateoneormorenewproductsRequestProductsItemPricingReminderNotification
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Whether reminder notifications are enabled.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Interval for reminder notifications.
    /// </summary>
    [JsonPropertyName("interval")]
    public CreateoneormorenewproductsRequestProductsItemPricingReminderNotificationInterval? Interval { get; set; }

    /// <summary>
    /// Length of the reminder interval (e.g., 1 week).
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

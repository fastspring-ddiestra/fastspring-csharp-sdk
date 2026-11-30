using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Settings related to subscription cancellation.
/// </summary>
[Serializable]
public record ResumeSubscriptionResponseCancellationSetting : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Type of cancellation setting (e.g., AFTER_LAST_NOTIFICATION).
    /// </summary>
    [JsonPropertyName("cancellation")]
    public string? Cancellation { get; set; }

    /// <summary>
    /// Unit of the cancellation interval (e.g., week, month).
    /// </summary>
    [JsonPropertyName("intervalUnit")]
    public string? IntervalUnit { get; set; }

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

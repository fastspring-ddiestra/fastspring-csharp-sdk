using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details about overdue payment settings.
/// </summary>
[Serializable]
public record ResumeSubscriptionResponsePaymentOverdue : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unit of the overdue payment interval (e.g., week, month).
    /// </summary>
    [JsonPropertyName("intervalUnit")]
    public string? IntervalUnit { get; set; }

    /// <summary>
    /// Length of the overdue payment interval.
    /// </summary>
    [JsonPropertyName("intervalLength")]
    public int? IntervalLength { get; set; }

    /// <summary>
    /// Total number of overdue payment intervals allowed.
    /// </summary>
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    /// <summary>
    /// Number of overdue payment notifications already sent.
    /// </summary>
    [JsonPropertyName("sent")]
    public int? Sent { get; set; }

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

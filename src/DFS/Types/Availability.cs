using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Active date range for the coupon. When omitted, the coupon has no
/// date restrictions. Returns `{}` in GET responses when not configured.
///
/// Accepted date formats for both `start` and `end`:
/// - ISO 8601: `2026-06-01T00:00:00Z`
/// - Date only: `2026-06-01`
/// - Date and time: `2026-06-01 00:00`
///
/// Validation rules:
/// - `start` must not be a past date.
/// - `end` must not be a past date.
/// - `end` must be after `start`.
/// </summary>
[Serializable]
public record Availability : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Start date and time for coupon validity.
    /// </summary>
    [JsonPropertyName("start")]
    public string? Start { get; set; }

    /// <summary>
    /// End date and time for coupon validity. Must be in the future and after `start`.
    /// </summary>
    [JsonPropertyName("end")]
    public string? End { get; set; }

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

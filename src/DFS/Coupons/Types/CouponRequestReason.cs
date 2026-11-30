using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Localized description of the discount, visible to customers at
/// checkout. Provide each translation as a key-value pair using the
/// ISO 639-1 language code as the key (e.g. `en`, `de`, `fr`).
/// </summary>
[Serializable]
public record CouponRequestReason : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// English localization.
    /// </summary>
    [JsonPropertyName("en")]
    public string? En { get; set; }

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

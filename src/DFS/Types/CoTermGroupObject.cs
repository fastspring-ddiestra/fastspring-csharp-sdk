using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Nested object representing the group data in a Create response.
/// </summary>
[Serializable]
public record CoTermGroupObject : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the co-term group.
    /// </summary>
    [JsonPropertyName("coTermGroupId")]
    public string? CoTermGroupId { get; set; }

    /// <summary>
    /// Display name of the group.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// List of criteria used to validate the group.
    /// </summary>
    [JsonPropertyName("groupingCriteria")]
    public IEnumerable<GroupingCriteria>? GroupingCriteria { get; set; }

    /// <summary>
    /// List of subscriptions in the group.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<CoTermGroupObjectSubscriptionsItem>? Subscriptions { get; set; }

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

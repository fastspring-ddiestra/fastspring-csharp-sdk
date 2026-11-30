using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[Serializable]
public record UpdateCoTermGroupRequest
{
    /// <summary>
    /// Unique identifier for the co-term group.
    /// </summary>
    [JsonIgnore]
    public required string CotermGroupId { get; set; }

    /// <summary>
    /// The operation to perform on the group.
    /// </summary>
    [JsonPropertyName("action")]
    public required UpdateCoTermGroupRequestAction Action { get; set; }

    /// <summary>
    /// Optional new name for the group.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// If true, returns an estimate without executing changes.
    /// </summary>
    [JsonPropertyName("preview")]
    public bool? Preview { get; set; }

    /// <summary>
    /// If true, executes changes immediately with proration.
    /// </summary>
    [JsonPropertyName("prorate")]
    public bool? Prorate { get; set; }

    /// <summary>
    /// List of Subscription IDs to add or remove.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<string> Subscriptions { get; set; } = new List<string>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

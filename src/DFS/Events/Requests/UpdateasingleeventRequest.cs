using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record UpdateasingleeventRequest
{
    /// <summary>
    /// The unique identifier for the event.
    /// </summary>
    [JsonIgnore]
    public required string EventId { get; set; }

    /// <summary>
    /// Indicates whether the event has been processed.
    /// </summary>
    [JsonPropertyName("processed")]
    public required bool Processed { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

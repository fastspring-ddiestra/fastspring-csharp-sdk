using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[Serializable]
public record CreateCoTermGroupRequest
{
    /// <summary>
    /// The ID of the account the subscriptions belong to.
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId { get; set; }

    /// <summary>
    /// Container for the group details.
    /// </summary>
    [JsonPropertyName("coTermGroup")]
    public required CreateCoTermGroupRequestCoTermGroup CoTermGroup { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

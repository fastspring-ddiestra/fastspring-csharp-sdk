using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record RetrieveAccountsRequest
{
    /// <summary>
    /// Unique identifier for the account.
    /// </summary>
    [JsonIgnore]
    public required string AccountId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record TransferSubscriptionsRequest
{
    /// <summary>
    /// Email address of the user initiating the transfer.
    /// </summary>
    [JsonPropertyName("initiatedBy")]
    public required string InitiatedBy { get; set; }

    /// <summary>
    /// Identifier of the account that currently owns the subscriptions to transfer.
    /// </summary>
    [JsonPropertyName("sourceAccountId")]
    public required string SourceAccountId { get; set; }

    [JsonPropertyName("targetAccount")]
    public required TransferSubscriptionsRequestTargetAccount TargetAccount { get; set; }

    /// <summary>
    /// List of subscription IDs to be transferred.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<string> Subscriptions { get; set; } = new List<string>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

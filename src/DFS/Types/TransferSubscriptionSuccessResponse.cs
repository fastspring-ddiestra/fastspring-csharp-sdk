using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record TransferSubscriptionSuccessResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// HTTP status code indicating the result of the transfer operation.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>
    /// Unique identifier of the site where the subscriptions reside.
    /// </summary>
    [JsonPropertyName("siteId")]
    public string? SiteId { get; set; }

    /// <summary>
    /// Unique identifier of the account from which subscriptions were transferred.
    /// </summary>
    [JsonPropertyName("sourceAccountId")]
    public string? SourceAccountId { get; set; }

    /// <summary>
    /// Unique identifier of the account to which subscriptions were transferred.
    /// </summary>
    [JsonPropertyName("targetAccountId")]
    public string? TargetAccountId { get; set; }

    /// <summary>
    /// List of subscription IDs that were successfully transferred.
    /// </summary>
    [JsonPropertyName("transferredSubscriptions")]
    public IEnumerable<string>? TransferredSubscriptions { get; set; }

    /// <summary>
    /// Details of any subscriptions that failed to transfer.
    /// </summary>
    [JsonPropertyName("failedSubscriptions")]
    public IEnumerable<TransferSubscriptionSuccessResponseFailedSubscriptionsItem>? FailedSubscriptions { get; set; }

    /// <summary>
    /// List of subscription IDs still associated with the source account after the transfer.
    /// </summary>
    [JsonPropertyName("remainingSubscriptions")]
    public IEnumerable<string>? RemainingSubscriptions { get; set; }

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

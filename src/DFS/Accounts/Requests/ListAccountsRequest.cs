using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListAccountsRequest
{
    /// <summary>
    /// Only return accounts with the given email address.
    /// </summary>
    [JsonIgnore]
    public string? Email { get; set; }

    /// <summary>
    /// Only return accounts with the given custom lookup key.
    /// </summary>
    [JsonIgnore]
    public string? Custom { get; set; }

    /// <summary>
    /// Only return accounts with the given global lookup key.
    /// </summary>
    [JsonIgnore]
    public string? Global { get; set; }

    /// <summary>
    /// Only return accounts with the given order ID.
    /// </summary>
    [JsonIgnore]
    public string? OrderId { get; set; }

    /// <summary>
    /// Only return accounts with the given order reference.
    /// </summary>
    [JsonIgnore]
    public string? OrderReference { get; set; }

    /// <summary>
    /// Only return accounts with the given subscription ID.
    /// </summary>
    [JsonIgnore]
    public string? SubscriptionId { get; set; }

    /// <summary>
    /// Only return accounts with the given product ID.
    /// </summary>
    [JsonIgnore]
    public string? Products { get; set; }

    /// <summary>
    /// Only return accounts with subscriptions in the corresponding state.
    /// </summary>
    [JsonIgnore]
    public ListAccountsRequestSubscriptions? Subscriptions { get; set; }

    /// <summary>
    /// Only return accounts that include refunds. You can only pass the value 'true' for this parameter.
    /// </summary>
    [JsonIgnore]
    public string? Refunds { get; set; }

    /// <summary>
    /// A limit on the number of objects to be returned per page (default limit is 50).
    /// </summary>
    [JsonIgnore]
    public double? Limit { get; set; }

    /// <summary>
    /// Specify which page of results should be returned.
    /// </summary>
    [JsonIgnore]
    public double? Page { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListSubscriptionsRequest
{
    /// <summary>
    /// Filter subscriptions by the associated account ID.
    /// </summary>
    [JsonIgnore]
    public string? AccountId { get; set; }

    /// <summary>
    /// Specify the beginning of a date range in yyyy-mm-dd format.
    /// </summary>
    [JsonIgnore]
    public DateOnly? Begin { get; set; }

    /// <summary>
    /// Specify the end of a date range in yyyy-mm-dd format.
    /// </summary>
    [JsonIgnore]
    public DateOnly? End { get; set; }

    /// <summary>
    /// Specify the event type to filter results. Valid values include `canceled`, `charged`, `created`, `deactivated`, `trialended`, or `trialstarted`.
    ///
    /// Must be used with the `begin` and `end` parameters.
    /// </summary>
    [JsonIgnore]
    public ListSubscriptionsRequestEvent? Event { get; set; }

    /// <summary>
    /// Filter subscriptions by specific product IDs.
    /// </summary>
    [JsonIgnore]
    public string? Products { get; set; }

    /// <summary>
    /// Specify the scope to filter by `test` or `live` subscriptions. If not provided, both live and test subscriptions are returned by default.
    /// </summary>
    [JsonIgnore]
    public ListSubscriptionsRequestScope? Scope { get; set; }

    /// <summary>
    /// Specify the subscription status to filter results. Valid values include `active`, `canceled`, `deactivated`, `overdue`, or `trial`.
    /// </summary>
    [JsonIgnore]
    public ListSubscriptionsRequestStatus? Status { get; set; }

    /// <summary>
    /// Specify the page number of results to retrieve. Defaults to 1 if not provided.
    /// </summary>
    [JsonIgnore]
    public int? Page { get; set; }

    /// <summary>
    /// Specify the maximum number of results per page. Defaults to 50 if not provided.
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

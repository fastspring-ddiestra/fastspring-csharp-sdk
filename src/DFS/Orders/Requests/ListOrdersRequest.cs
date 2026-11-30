using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListOrdersRequest
{
    /// <summary>
    /// Filters results to include transactions after the specified begin date (in YYYY-MM-DD format). Must be at least one day before the specified end date.
    /// </summary>
    [JsonIgnore]
    public DateOnly? Begin { get; set; }

    /// <summary>
    /// Filters results to include transactions within a certain time frame.
    /// </summary>
    [JsonIgnore]
    public int? Days { get; set; }

    /// <summary>
    /// Filters results to include transactions before the specified end date (in YYYY-MM-DD format).
    /// </summary>
    [JsonIgnore]
    public DateOnly? End { get; set; }

    /// <summary>
    /// Limits the number of order records returned per page (default is 50 records).
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    /// <summary>
    /// Specifies the page number of results to be returned; used together with limit to control pagination.
    /// </summary>
    [JsonIgnore]
    public int? Page { get; set; }

    /// <summary>
    /// Filters results to include only transactions involving the specified product path(s).
    /// </summary>
    [JsonIgnore]
    public string? Products { get; set; }

    /// <summary>
    /// Filters results to include or exclude subscription rebill transactions.
    ///
    /// If `true`, the results will include subscription rebill transactions.
    ///
    /// If `false`, the results will exclude subscription rebill transactions.
    /// </summary>
    [JsonIgnore]
    public bool? Rebill { get; set; }

    /// <summary>
    /// Filters results to include orders with or without returns; response includes returns array with return IDs where applicable.
    /// </summary>
    [JsonIgnore]
    public bool? Returns { get; set; }

    /// <summary>
    /// Filters results to include live transactions, test transactions, or both.
    /// </summary>
    [JsonIgnore]
    public ListOrdersRequestScope? Scope { get; set; }

    /// <summary>
    /// Filters results by transaction status.
    ///
    /// `completed` = successful orders
    ///
    /// `canceled` = declined orders
    ///
    /// `failed` = transaction failed to complete
    /// </summary>
    [JsonIgnore]
    public ListOrdersRequestStatus? Status { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

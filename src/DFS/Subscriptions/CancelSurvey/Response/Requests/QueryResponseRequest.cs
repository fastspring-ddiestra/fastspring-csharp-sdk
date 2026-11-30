using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[Serializable]
public record QueryResponseRequest
{
    /// <summary>
    /// Start of the query window (ISO 8601 format).
    /// </summary>
    [JsonPropertyName("startDate")]
    public required DateTime StartDate { get; set; }

    /// <summary>
    /// End of the query window (ISO 8601 format).
    /// </summary>
    [JsonPropertyName("endDate")]
    public required DateTime EndDate { get; set; }

    /// <summary>
    /// Optional filter to limit results to a specific product.
    /// </summary>
    [JsonPropertyName("productPath")]
    public string? ProductPath { get; set; }

    [JsonPropertyName("pagination")]
    public required QueryResponseRequestPagination Pagination { get; set; }

    [JsonPropertyName("sorting")]
    public QueryResponseRequestSorting? Sorting { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

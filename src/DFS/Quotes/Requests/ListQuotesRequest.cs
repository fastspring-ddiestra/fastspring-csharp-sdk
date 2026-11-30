using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListQuotesRequest
{
    /// <summary>
    /// Email address of the user who created the quote.
    /// </summary>
    [JsonIgnore]
    public string? CreatedEmail { get; set; }

    /// <summary>
    /// If set to `true`, only the quote ID is returned in the response.
    /// </summary>
    [JsonIgnore]
    public bool? OnlyQuoteId { get; set; }

    /// <summary>
    /// Filter results by specific status values.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<ListQuotesRequestStatusesItem> Statuses { get; set; } =
        new List<ListQuotesRequestStatusesItem>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

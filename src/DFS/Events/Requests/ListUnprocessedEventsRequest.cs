using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ListUnprocessedEventsRequest
{
    /// <summary>
    /// The number of days for which the data is requested, with a maximum of 30 days. The /events endpoint does not return events that are more than 30 days old. Send either `days` or `begin`; when `days` is present it takes precedence and `begin`/`end` are ignored. Without either, the API returns 200 with `result` `error` ("Begin required.").
    /// </summary>
    [JsonIgnore]
    public int? Days { get; set; }

    /// <summary>
    /// Filter boundary date. Accepts two formats:
    /// - Date string: YYYY-MM-DD (e.g., 2025-01-15)
    /// - Epoch milliseconds: Unix timestamp in milliseconds (e.g., 1705276800000)
    /// </summary>
    [JsonIgnore]
    public DateOnly? Begin { get; set; }

    /// <summary>
    /// Filter boundary date. Accepts two formats:
    /// - Date string: YYYY-MM-DD (e.g., 2025-01-15)
    /// - Epoch milliseconds: Unix timestamp in milliseconds (e.g., 1705276800000)
    /// </summary>
    [JsonIgnore]
    public DateOnly? End { get; set; }

    /// <summary>
    /// Filter events by webhook endpoint ID
    /// </summary>
    [JsonIgnore]
    public string? Webhook { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record TaxRequest
{
    /// <summary>
    /// Page number for paginated results.
    /// </summary>
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    /// <summary>
    /// Maximum number of items across all groups to include per page.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    /// <summary>
    /// One or more country/currency groups to evaluate in a single call.
    /// </summary>
    [JsonPropertyName("groups")]
    public IEnumerable<TaxGroup> Groups { get; set; } = new List<TaxGroup>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

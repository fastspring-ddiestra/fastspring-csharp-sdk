using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record RetrieveQuotesRequest
{
    /// <summary>
    /// A unique identifier for the quote.
    /// </summary>
    [JsonIgnore]
    public required string QuoteId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

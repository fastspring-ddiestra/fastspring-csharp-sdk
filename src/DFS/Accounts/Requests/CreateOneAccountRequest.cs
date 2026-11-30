using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record CreateOneAccountRequest
{
    [JsonPropertyName("contact")]
    public required CreateOneAccountRequestContact Contact { get; set; }

    /// <summary>
    /// Two-letter language code (<see href="https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes">ISO 639</see>).
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Two-letter country code (<see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO 3166-1 alpha-2</see>).
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    [JsonPropertyName("lookup")]
    public CreateOneAccountRequestLookup? Lookup { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

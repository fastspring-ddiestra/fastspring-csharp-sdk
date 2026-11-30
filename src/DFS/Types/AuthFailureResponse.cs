using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;

namespace DFS;

/// <summary>
/// Spring Security's default error body, sent by the quote, invoice and data services on authentication failures.
/// </summary>
[Serializable]
public record AuthFailureResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// When the request was rejected. The invoice service returns epoch milliseconds (for example `1795609058048`); the quote and data services return an ISO 8601 string (for example `2026-11-25T12:17:33.195+00:00`).
    /// </summary>
    [JsonPropertyName("timestamp")]
    public OneOf<long, string>? Timestamp { get; set; }

    [JsonPropertyName("status")]
    public int? Status { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }

    /// <summary>
    /// Error message. Only the data service returns it, usually empty.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("path")]
    public string? Path { get; set; }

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

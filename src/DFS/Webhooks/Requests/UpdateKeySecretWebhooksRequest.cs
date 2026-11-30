using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record UpdateKeySecretWebhooksRequest
{
    /// <summary>
    /// The URL associated with the webhook endpoint.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <summary>
    /// The new HMAC secret key for signing webhook payloads.
    /// </summary>
    [JsonPropertyName("hmacSecret")]
    public required string HmacSecret { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Returned for validation failures and request errors.
///
/// **Note:** These errors return `200 OK`. Always check the `result`
/// field rather than relying on the HTTP status code alone.
/// </summary>
[Serializable]
public record CouponErrorResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Path identifier of the coupon relevant to the error.
    /// </summary>
    [JsonPropertyName("coupon")]
    public string? Coupon { get; set; }

    /// <summary>
    /// The operation that was attempted.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// Indicates the operation failed.
    /// </summary>
    [JsonPropertyName("result")]
    public CouponErrorResponseResult? Result { get; set; }

    /// <summary>
    /// Description of why the request failed.
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; set; }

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

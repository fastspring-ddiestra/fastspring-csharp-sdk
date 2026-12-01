using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record AddCodesSuccessResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Path identifier of the coupon the codes were added to.
    /// </summary>
    [JsonPropertyName("coupon")]
    public string? Coupon { get; set; }

    /// <summary>
    /// The codes as they were submitted in the request — echoed
    /// verbatim, including any case variation.
    ///
    /// **Code handling**
    ///
    /// - **Request echo, not stored state:** This array reflects the
    ///   request payload, not what was persisted. Codes are
    ///   normalized to uppercase on storage, and duplicates
    ///   (including case-insensitive duplicates) are silently
    ///   deduped. The response is not a reliable indicator of what
    ///   was actually stored.
    /// - **Verification:** Call `GET /coupons/{coupon_id}/codes`
    ///   after a write to confirm the stored codes.
    /// </summary>
    [JsonPropertyName("codes")]
    public IEnumerable<string>? Codes { get; set; }

    /// <summary>
    /// `success`, or `error` when the operation failed. These errors return `200 OK` with the
    /// reason in `error`: always check `result`.
    /// </summary>
    [JsonPropertyName("result")]
    public AddCodesSuccessResponseResult? Result { get; set; }

    /// <summary>
    /// Why the operation failed. Present only when `result` is `error`.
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

using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record AddCodesRequest
{
    /// <summary>
    /// The unique path identifier for the coupon.
    /// </summary>
    [JsonIgnore]
    public required string CouponId { get; set; }

    /// <summary>
    /// Coupon codes to add to the coupon.
    ///
    /// **Code handling**
    ///
    /// - **Case:** Codes are normalized to uppercase on storage.
    ///   `summer10` and `SUMMER10` are stored as the same code.
    /// - **Duplicates:** Duplicate codes within a single request do
    ///   not cause the request to be rejected. The API accepts the
    ///   request, returns `result: success`, and echoes every
    ///   submitted code verbatim in the response. However, storage
    ///   silently dedupes (case-insensitively) to a single entry per
    ///   unique code. Call `GET /coupons/{coupon_id}/codes`
    ///   after the write to confirm the stored state.
    /// - **Format:** Alphanumeric characters, hyphens, and
    ///   underscores only. Spaces and other special characters are
    ///   rejected.
    /// </summary>
    [JsonPropertyName("codes")]
    public IEnumerable<string> Codes { get; set; } = new List<string>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

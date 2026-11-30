using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Coupons;

[Serializable]
public record DeleteCodesRequest
{
    /// <summary>
    /// The unique path identifier for the coupon.
    /// </summary>
    [JsonIgnore]
    public required string CouponId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

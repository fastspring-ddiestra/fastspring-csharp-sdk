using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record RetrieveCouponsRequest
{
    /// <summary>
    /// The unique path identifier for the coupon.
    /// </summary>
    [JsonIgnore]
    public required string CouponId { get; set; }

    /// <summary>
    /// When `true`, expands product path identifiers to full product objects in the `products` array of the response.
    /// </summary>
    [JsonIgnore]
    public bool? Expand { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

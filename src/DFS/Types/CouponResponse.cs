using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Full coupon details.
/// </summary>
[Serializable]
public record CouponResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique coupon path identifier.
    /// </summary>
    [JsonPropertyName("coupon")]
    public string? Coupon { get; set; }

    [JsonPropertyName("discount")]
    public DiscountResponseConfig? Discount { get; set; }

    /// <summary>
    /// Number of billing periods the discount applies to. `null` means unlimited.
    /// </summary>
    [JsonPropertyName("discountPeriodCount")]
    public int? DiscountPeriodCount { get; set; }

    /// <summary>
    /// Indicates the discount applies starting in the first billing
    /// period.
    ///
    /// **Note:** Only present in the response when `true`. Absence
    /// of this field indicates `false`.
    /// </summary>
    [JsonPropertyName("applyDiscountImmediately")]
    public bool? ApplyDiscountImmediately { get; set; }

    /// <summary>
    /// Indicates whether this discount stacks with other active discounts.
    /// </summary>
    [JsonPropertyName("combine")]
    public bool? Combine { get; set; }

    /// <summary>
    /// **(Beta)** Indicates the discount applies to the entire order
    /// subtotal. Only returned for coupons created by accounts enrolled
    /// in the closed Order-Level Coupons beta.
    ///
    /// **Note:** Only present in the response when `true`. Absence
    /// of this field indicates `false`.
    /// </summary>
    [JsonPropertyName("orderLevelDiscount")]
    public bool? OrderLevelDiscount { get; set; }

    /// <summary>
    /// Localized discount description. Returns `{}` when no reason is configured.
    /// </summary>
    [JsonPropertyName("reason")]
    public Dictionary<string, string>? Reason { get; set; }

    /// <summary>
    /// Maximum number of times this discount can be applied. Returns
    /// as a string. `""` means unlimited.
    ///
    /// **Note:** Sending `limit: 0` on create or update is stored
    /// and returned as `""`.
    /// </summary>
    [JsonPropertyName("limit")]
    public string? Limit { get; set; }

    /// <summary>
    /// Active date range for the coupon. Returns `{}` when no date restrictions are configured.
    /// </summary>
    [JsonPropertyName("available")]
    public CouponResponseAvailable? Available { get; set; }

    /// <summary>
    /// Coupon codes associated with this coupon.
    ///
    /// **Code handling**
    ///
    /// - **Case:** Codes are normalized to uppercase on storage. A
    ///   code submitted as `summer10` is stored and returned as
    ///   `SUMMER10`. Case is not preserved — treat the uppercased
    ///   form as canonical.
    /// - **Pagination:** Limited to 1,000 items on this endpoint.
    ///   Use `GET /coupons/{coupon_id}/codes` to retrieve the
    ///   full list for coupons with more than 1,000 codes.
    /// </summary>
    [JsonPropertyName("codes")]
    public IEnumerable<string>? Codes { get; set; }

    /// <summary>
    /// Product path identifiers this discount applies to. Returns an empty array if the discount applies to all products. Returns full product objects when the `expand` query parameter is `true`.
    /// </summary>
    [JsonPropertyName("products")]
    public IEnumerable<object>? Products { get; set; }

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

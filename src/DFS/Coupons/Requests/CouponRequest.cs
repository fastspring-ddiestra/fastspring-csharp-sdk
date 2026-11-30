using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record CouponRequest
{
    /// <summary>
    /// Unique coupon path identifier. Accepts alphanumeric characters, hyphens, and underscores only.
    /// </summary>
    [JsonPropertyName("coupon")]
    public required string Coupon { get; set; }

    /// <summary>
    /// **(Beta)** Applies the discount to the entire order subtotal
    /// rather than individual line items. The discount is proportionally
    /// allocated across eligible items, excluding add-ons and fees.
    /// Taxes are calculated after the discount is applied.
    ///
    /// **This field is part of the closed, invite-only Order-Level
    /// Coupons beta.** Only accounts enrolled in the beta can set this
    /// field to `true`.
    ///
    /// When `true`, the following values are server-enforced regardless
    /// of what is sent in the request:
    ///
    /// | Field | Enforced value |
    /// |---|---|
    /// | `combine` | `true` |
    /// | `applyDiscountImmediately` | `true` |
    /// | `discountPeriodCount` | `1` |
    ///
    /// The `discount.type` must be `flat` when `orderLevelDiscount`
    /// is `true`.
    /// </summary>
    [JsonPropertyName("orderLevelDiscount")]
    public bool? OrderLevelDiscount { get; set; }

    /// <summary>
    /// Enables multi-tier discount mode for tiered subscription offers.
    /// When `true`, the `discounts` array is required in place of the
    /// `discount` object. Cannot be `true` if `orderLevelDiscount`
    /// is `true`.
    /// </summary>
    [JsonPropertyName("hasMultiDiscount")]
    public bool? HasMultiDiscount { get; set; }

    [JsonPropertyName("discount")]
    public DiscountConfig? Discount { get; set; }

    /// <summary>
    /// Array of multi-tier discount configurations. Required when
    /// `hasMultiDiscount` is `true`. Tiers are automatically sorted
    /// descending by duration.
    ///
    /// Constraints:
    /// - Must contain between 2 and 25 tiers.
    /// - A product path may only appear in one tier.
    /// - At most one tier may omit the `products` array (applies to
    ///   all products).
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<MultiDiscountTier>? Discounts { get; set; }

    /// <summary>
    /// Number of billing periods the discount applies to. Accepts
    /// values from `0` to `365`. `0` is treated as unlimited and
    /// stored as `null` in the response.
    ///
    /// Ignored and forced to `1` when `orderLevelDiscount` is `true`.
    /// </summary>
    [JsonPropertyName("discountPeriodCount")]
    public int? DiscountPeriodCount { get; set; }

    /// <summary>
    /// Applies the discount starting in the first billing period rather
    /// than the next renewal period. Requires a feature flag on your
    /// account.
    ///
    /// Ignored and forced to `true` when `orderLevelDiscount` is `true`.
    /// </summary>
    [JsonPropertyName("applyDiscountImmediately")]
    public bool? ApplyDiscountImmediately { get; set; }

    /// <summary>
    /// Allows this discount to stack with other active discounts. Forced to `true` when `orderLevelDiscount` is `true`.
    /// </summary>
    [JsonPropertyName("combine")]
    public bool? Combine { get; set; }

    /// <summary>
    /// Automatically selects the most favorable discount for the
    /// customer when multiple discounts are applicable. Only applies
    /// when `combine` is `false`. Requires a feature flag on your
    /// account.
    ///
    /// **Note:** This field is accepted without error but has no effect
    /// until the feature flag is enabled. It is not returned in GET
    /// responses.
    /// </summary>
    [JsonPropertyName("autoSelectDiscount")]
    public bool? AutoSelectDiscount { get; set; }

    /// <summary>
    /// Localized description of the discount, visible to customers at
    /// checkout. Provide each translation as a key-value pair using the
    /// ISO 639-1 language code as the key (e.g. `en`, `de`, `fr`).
    /// </summary>
    [JsonPropertyName("reason")]
    public CouponRequestReason? Reason { get; set; }

    /// <summary>
    /// Maximum number of times this discount can be applied across all
    /// customers and codes. `0` means unlimited.
    ///
    /// **Note:** This value is returned as a string in GET responses.
    /// `0` sent → `""` received. Both represent unlimited.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    [JsonPropertyName("available")]
    public Availability? Available { get; set; }

    /// <summary>
    /// Coupon codes that activate this discount at checkout.
    ///
    /// **Code handling**
    ///
    /// - **Case:** Codes are normalized to uppercase on storage.
    ///   `summer10` and `SUMMER10` are stored as the same code.
    /// - **Duplicates:** Duplicate codes within this array are
    ///   accepted without error and echoed verbatim in the response,
    ///   but storage silently dedupes (case-insensitively) to a
    ///   single entry per unique code. Call
    ///   `GET /coupons/{coupon_id}/codes` after the write to
    ///   confirm the stored state.
    /// - **Format:** Alphanumeric characters, hyphens, and
    ///   underscores only. Spaces and other special characters are
    ///   rejected.
    /// </summary>
    [JsonPropertyName("codes")]
    public IEnumerable<string>? Codes { get; set; }

    /// <summary>
    /// Product path identifiers this discount applies to. An empty array applies the discount to all eligible products.
    /// </summary>
    [JsonPropertyName("products")]
    public IEnumerable<string>? Products { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

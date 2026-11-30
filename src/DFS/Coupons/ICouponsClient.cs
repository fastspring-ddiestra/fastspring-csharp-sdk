using DFS.Coupons;

namespace DFS;

public partial interface ICouponsClient
{
    public ICodesClient Codes { get; }

    /// <summary>
    /// Returns an array of all coupon path identifiers.
    ///
    /// **Note:** Returns path identifiers only — not full coupon objects.
    /// Use `GET /coupons/{coupon_id}` to retrieve full details for a specific
    /// coupon. Expansion is not supported on this endpoint.
    /// </summary>
    WithRawResponseTask<ListCouponsResponse> ListAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a new coupon or updates an existing one. The operation is
    /// determined automatically based on whether the `coupon` path identifier
    /// already exists — no separate update endpoint is required.
    ///
    /// The `action` field in the response confirms which operation was
    /// performed: `coupon.create` or `coupon.update`.
    ///
    /// **Warning:** Including the `codes` array in an update request
    /// permanently replaces all existing codes. Omit the `codes` field to
    /// preserve existing codes.
    /// </summary>
    WithRawResponseTask<CreateCouponsResponse> CreateAsync(
        CouponRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns full details for a specific coupon by its path identifier.
    /// </summary>
    WithRawResponseTask<CouponResponse> RetrieveAsync(
        RetrieveCouponsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Adds new codes to an existing coupon. This operation is additive —
    /// existing codes are preserved and the new codes are appended.
    ///
    /// **Code handling**
    ///
    /// - **Case:** Codes are normalized to uppercase on storage. `summer10`
    ///   and `SUMMER10` are treated as the same code.
    /// - **Duplicates:** Duplicate codes within a single request are
    ///   accepted without error and echoed verbatim in the response, but
    ///   storage silently dedupes to a single entry per unique
    ///   (case-insensitive) code. Call
    ///   `GET /coupons/{coupon_id}/codes` after a write to confirm the
    ///   stored state.
    /// - **Format:** Codes must contain only alphanumeric characters,
    ///   hyphens, and underscores. Spaces and other special characters
    ///   are rejected.
    /// </summary>
    WithRawResponseTask<AddCodesSuccessResponse> CreateCodesAsync(
        AddCodesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Permanently deletes a coupon by its path identifier.
    ///
    /// **Warning:** A coupon cannot be deleted while it has active codes.
    /// Remove all codes first using `DELETE /coupons/{coupon_id}/codes`,
    /// then delete the coupon.
    /// </summary>
    WithRawResponseTask<DeleteCouponSuccessResponse> DeleteAsync(
        DeleteCouponsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

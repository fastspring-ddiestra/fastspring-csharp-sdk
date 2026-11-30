using DFS;

namespace DFS.Coupons;

public partial interface ICodesClient
{
    /// <summary>
    /// Returns all codes associated with a coupon.
    ///
    /// **Note:** Use this endpoint to retrieve the full list of codes for
    /// coupons with more than 1,000 codes. The `GET /coupons/{coupon_id}`
    /// endpoint returns a maximum of 1,000 codes.
    /// </summary>
    WithRawResponseTask<CouponCodesResponse> ListAsync(
        ListCodesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Permanently deletes all codes for a coupon.
    ///
    /// **Warning:** After this operation, the coupon will have no active
    /// codes and cannot be applied at checkout until new codes are added
    /// via `POST /coupons/{coupon_id}`.
    /// </summary>
    WithRawResponseTask<DeleteCodesSuccessResponse> DeleteAsync(
        DeleteCodesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

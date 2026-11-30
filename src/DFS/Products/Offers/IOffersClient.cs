using DFS;

namespace DFS.Products;

public partial interface IOffersClient
{
    /// <summary>
    /// Retrieves product offers based on a specific `product_path` and offer type.
    /// </summary>
    WithRawResponseTask<GetAllOffersforProductByOfferTypeSuccessResponse> RetrieveAsync(
        RetrieveOffersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates product offers or updates existing product offers.
    ///
    /// You can configure product offers to enhance the customer shopping experience by suggesting complementary or alternative products.
    /// </summary>
    WithRawResponseTask<ProductOffersResponses> CreateOrUpdateAsync(
        CreateorupdateProductOffersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

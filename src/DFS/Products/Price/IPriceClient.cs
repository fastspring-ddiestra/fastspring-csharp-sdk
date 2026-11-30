using DFS;

namespace DFS.Products;

public partial interface IPriceClient
{
    /// <summary>
    /// Returns all prices for all products, including product discount details.
    /// </summary>
    WithRawResponseTask<GetAllProductPriceSuccessResponse> ListAsync(
        ListPriceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves prices for a specific product with the given `product_path`, including product discount details.
    /// </summary>
    WithRawResponseTask<GetProductPriceSuccessResponse> RetrieveAsync(
        RetrievePriceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

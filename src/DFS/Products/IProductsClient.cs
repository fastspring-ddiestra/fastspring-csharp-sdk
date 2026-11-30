using DFS.Products;
using OneOf;

namespace DFS;

public partial interface IProductsClient
{
    public IOffersClient Offers { get; }
    public IPriceClient Price { get; }

    /// <summary>
    /// Returns a list of all product path IDs.
    /// </summary>
    WithRawResponseTask<GetAllProducts> ListAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates products or updates existing products.
    ///
    /// If you are creating products in bulk, you can add up to 300 at a time.
    /// </summary>
    WithRawResponseTask<OneOf<CreateProductsResponse, UpdateProductsResponse>> CreateOrUpdateAsync(
        CreateoneormorenewproductsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the details of an existing product with the given `product_path`.
    /// </summary>
    WithRawResponseTask<GetProductsByPth> RetrieveAsync(
        RetrieveProductsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a product with the given `product_path`.
    /// </summary>
    WithRawResponseTask<DeleteProductSuccessResponse> DeleteAsync(
        DeleteProductsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Preview estimated indirect taxes (VAT, GST, sales tax) for products before checkout.
    ///
    /// Returns per-item details:
    /// - `jurisdiction`, `taxType`, `taxRate`, `taxPercent`, `taxPrice`, and localized display amounts.
    ///
    /// Send requests as one or more country/currency groups:
    /// - U.S. groups: include `zip` at the **group level** to compute sales tax. If omitted, the response may return `taxRate: 0` and `taxPrice: 0`. ZIP is only supported at the group level.
    /// - Pricing:
    ///
    ///
    ///   - Virtual/non-catalog items: `pricing.price` is required.
    ///   - Catalog items: if `pricing.price` (or `price`) is provided, it overrides the catalog price for the preview.
    /// </summary>
    WithRawResponseTask<TaxResponse> PreviewTaxAsync(
        TaxRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

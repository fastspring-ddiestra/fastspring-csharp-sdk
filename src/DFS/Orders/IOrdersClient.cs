namespace DFS;

public partial interface IOrdersClient
{
    /// <summary>
    /// Returns a list of your orders by order ID.
    /// </summary>
    WithRawResponseTask<GetAllOrders> ListAsync(
        ListOrdersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates order tags and attributes.
    ///
    /// Active subscriptions with these attributes will automatically update to reflect the new tags and attributes.
    /// </summary>
    WithRawResponseTask<UpdateOrderTagsResponse> UpdateAsync(
        UpdateOrderTagsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the details of an order with the given `order_id`.
    ///
    /// If you specify multiple order IDs in the request, the response will return an array with each order object.
    /// </summary>
    WithRawResponseTask<GetOrdersById> RetrieveAsync(
        RetrieveOrdersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

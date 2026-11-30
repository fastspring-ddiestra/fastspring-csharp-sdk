namespace DFS;

public partial interface IInvoicesClient
{
    /// <summary>
    /// Creates and finalizes a new invoice with custom contacts, items, pricing, and optional payment configuration.
    ///
    /// This endpoint returns a detailed invoice object, including totals, payment URLs, and contact metadata, based on the request body provided.
    /// </summary>
    WithRawResponseTask<InvoicePostResponse> CreateAsync(
        InvoiceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the full details of an invoice using its unique `invoiceId`.
    ///
    /// This endpoint returns all invoice metadata, contacts, items, organization info, and calculated financial totals including tax, discount, and shipping.
    /// </summary>
    WithRawResponseTask<InvoiceGetResponse> RetrieveAsync(
        RetrieveInvoicesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

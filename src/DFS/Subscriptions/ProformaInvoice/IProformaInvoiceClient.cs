using DFS;

namespace DFS.Subscriptions;

public partial interface IProformaInvoiceClient
{
    /// <summary>
    /// Creates a new proforma invoice that reflects changes you want to make to a subscription.
    /// </summary>
    WithRawResponseTask<ProformaCreateInvoiceResponse> CreateAsync(
        CreateProformaInvoiceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves a proforma invoice for the given `subscription_id`.
    ///
    /// The invoice FastSpring returns provides an estimate of charges for the upcoming billing period, without taking into account any proposed changes to the plan.
    /// </summary>
    WithRawResponseTask<ProformaInvoiceResponse> RetrieveAsync(
        RetrieveProformaInvoiceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

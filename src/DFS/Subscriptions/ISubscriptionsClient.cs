using DFS.Subscriptions;

namespace DFS;

public partial interface ISubscriptionsClient
{
    public ICotermClient Coterm { get; }
    public IProformaInvoiceClient ProformaInvoice { get; }
    public ICancelSurveyClient CancelSurvey { get; }

    /// <summary>
    /// Returns a list of all subscription IDs.
    /// </summary>
    WithRawResponseTask<GetAllSubscriptionsInstancesResponse> ListAsync(
        ListSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates active subscriptions, including product changes, discounts, add-ons, renewal settings, and more.
    /// </summary>
    WithRawResponseTask<UpdateSubscriptionResponse> UpdateAsync(
        UpdateSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Generates a preview of the estimated charges, credits, or refunds for a subscription before making any changes.
    ///
    /// This endpoint returns a prorated estimate for only one subscription per request.
    /// </summary>
    WithRawResponseTask<EstimateSubscriptionSuccessResponse> EstimateAsync(
        EstimateSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Transfers up to 20 subscriptions from a source account to a target account within the same `siteId`.
    ///
    ///
    ///
    ///   - `sourceAccountId` and `targetAccountId` (if provided) must reference the same `siteId`.
    ///   - A maximum of 20 subscriptions can be transferred per request.
    ///
    ///
    /// In the “Try It!” panel, open the **EXAMPLES** dropdown to select a request example:
    ///
    ///
    ///
    ///   | **Request example**             | **When to use it**                                                                                          |
    ///   | ---------------------------- | ---------------------------------------------------------------------------------------------------------- |
    ///   | New Account Transfer     | Create a new target account **and** transfer subscriptions in one call.                                     |
    ///   | Existing Account Transfer | Transfer subscriptions to an **existing** target account.                                                  |
    /// </summary>
    WithRawResponseTask<TransferSubscriptionSuccessResponse> TransferAsync(
        TransferSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the details of a subscription with the given `subscription_id`.
    /// </summary>
    WithRawResponseTask<GetASubscriptionResponse> RetrieveAsync(
        RetrieveSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Cancels an active subscription with the given `subscription_id`.
    /// </summary>
    WithRawResponseTask<CancelSubscriptionResponse> CancelAsync(
        CancelSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns an array of order objects associated with the given `subscription_id`.
    ///
    /// Each order object provides detailed information about transactions related to the subscription, including:
    /// - **Original Order**: The initial purchase associated with the subscription.
    /// - **Rebills**: Recurring transactions for subscription renewals.
    /// - **Prorations and Edits**: Transactions related to prorated adjustments or subscription changes.
    /// </summary>
    WithRawResponseTask<IEnumerable<SubscriptionEntriesResponseItem>> ListEntriesAsync(
        ListEntriesSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Charges a customer for their [managed subscription](https://developer.fastspring.com/docs/managed-subscriptions-and-usage-based-billing).
    ///
    /// This API processes charges immediately and sends notifications to the customer. It is used for managed subscriptions that rely on seller actions for charges, reminders, and deactivation, with no internal subscription date tracking.
    ///
    /// For large rebill volumes (e.g., January 1st annual renewals), we recommend to divide workloads into batches and call the endpoint sequentially, waiting for each batch to complete.Partial failures in a batch are detailed in the response for each subscription.
    ///
    /// **Note:** Routine payment failures (e.g., insufficient funds, soft decline) are now returned with a `200` status instead of `400`. The per-subscription `result` field indicates whether that subscription succeeded or failed; see the `error` object for failure details. `400` is now reserved for requests that were rejected outright — a hard decline blocking retry until the payment method is updated, or a subscription that has exceeded its max retry limit.
    /// </summary>
    WithRawResponseTask<ChargeSubscriptionResponse> RebillAsync(
        ChargeSubscriptionRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Pauses a subscription with the given `subscription_id`.
    ///
    /// The subscription pauses on the next billing cycle date and transitions to a "paused" status instead of charging the customer.
    /// </summary>
    WithRawResponseTask<PauseSubscriptionResponse> PauseAsync(
        PauseSubscriptionRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Resumes a subscription that has been scheduled for a pause.
    ///
    /// If you cancel an upcoming pause, FastSpring will immediately charge the customer and start a new billing cycle.
    /// </summary>
    WithRawResponseTask<ResumeSubscriptionResponse> ResumeAsync(
        ResumeSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a session that allows a buyer to reactivate a trial subscription and convert it to a paid subscription.
    ///
    /// **Preconditions:**
    ///
    /// - The subscription is a trial without any payment method added.
    /// - The subscription was deactivated because the trial period ended without a payment method being added.
    /// - The subscription conversion period is still active.
    /// - Conversion is enabled for the subscription.
    /// - The reactivation request is made within the allowed conversion period: Deactivation date + conversion days &lt;= API call date.
    /// </summary>
    WithRawResponseTask<ConvertExpiredTrialWithoutPaymentMethodResponse> ConvertAsync(
        ConvertSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns an array of subscription plan change history entries, detailing what changed, when the change occurred, and how it was modified.
    /// </summary>
    WithRawResponseTask<SubscriptionHistoryResponse> ListHistoryAsync(
        ListHistorySubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

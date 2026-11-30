namespace DFS;

public partial interface IAccountsClient
{
    /// <summary>
    /// Returns a list of your accounts.
    ///
    /// If no parameters are sent, the operation will return an array of account IDs.
    /// </summary>
    WithRawResponseTask<GetAllAccounts> ListAsync(
        ListAccountsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a new account object.
    ///
    /// When you create an account, we recommend to include the customer's country. Some transactions may fail if you do not include it, as this field is required for specific payment methods.
    /// </summary>
    WithRawResponseTask<CreateOneAccountResponse> CreateAsync(
        CreateOneAccountRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the details of an account with the given `account_id`.
    /// </summary>
    WithRawResponseTask<GetOneAccount> RetrieveAsync(
        RetrieveAccountsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates an account by setting the values of the parameters passed. Any parameters not provided are left unchanged.
    /// </summary>
    WithRawResponseTask<UpdateOneAccountResponse> UpdateAsync(
        UpdateOneAccountRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns the URL of a customer's Account Management Portal.
    ///
    /// To direct customers to land on the **Subscriptions** tab instead of the **Orders** tab, append <c>#/subscriptions</c> to the URL returned in the API response.
    /// </summary>
    WithRawResponseTask<AuthenticateAccount> RetrieveAuthenticateAsync(
        RetrieveAuthenticateAccountsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}

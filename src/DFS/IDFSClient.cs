using DFS.Data;

namespace DFS;

public partial interface IDFSClient
{
    public IAccountsClient Accounts { get; }
    public ICouponsClient Coupons { get; }
    public IEventsClient Events { get; }
    public IInvoicesClient Invoices { get; }
    public IOrdersClient Orders { get; }
    public IProductsClient Products { get; }
    public IQuotesClient Quotes { get; }
    public IReturnsClient Returns { get; }
    public ISubscriptionsClient Subscriptions { get; }
    public IWebhooksClient Webhooks { get; }
    public IDataClient Data { get; }
}

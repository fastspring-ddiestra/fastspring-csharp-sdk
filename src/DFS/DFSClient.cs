using DFS.Core;
using DFS.Data;

namespace DFS;

public partial class DFSClient : IDFSClient
{
    private readonly RawClient _client;

    public DFSClient(
        string? username = null,
        string? password = null,
        ClientOptions? clientOptions = null
    )
    {
        username ??= GetFromEnvironmentOrThrow(
            "FASTSPRING_USERNAME",
            "Please pass in username or set the environment variable FASTSPRING_USERNAME."
        );
        password ??= GetFromEnvironmentOrThrow(
            "FASTSPRING_PASSWORD",
            "Please pass in password or set the environment variable FASTSPRING_PASSWORD."
        );
        clientOptions ??= new ClientOptions();
        var platformHeaders = new Headers(
            new Dictionary<string, string>()
            {
                { "X-Fern-Language", "C#" },
                { "X-Fern-SDK-Name", "Dfs.Sdk" },
                { "X-Fern-SDK-Version", global::DFS.Version.Current },
                { "User-Agent", "Dfs.Sdk/1.0.0" },
            }
        );
        foreach (var header in platformHeaders)
        {
            if (!clientOptions.Headers.ContainsKey(header.Key))
            {
                clientOptions.Headers[header.Key] = header.Value;
            }
        }
        var clientOptionsWithAuth = clientOptions.Clone();
        clientOptionsWithAuth.Headers["Authorization"] =
            $"Basic {Convert.ToBase64String(global::System.Text.Encoding.UTF8.GetBytes($"{username}:{password}"))}";
        _client = new RawClient(clientOptionsWithAuth);
        Accounts = new AccountsClient(_client);
        Coupons = new CouponsClient(_client);
        Events = new EventsClient(_client);
        Invoices = new InvoicesClient(_client);
        Orders = new OrdersClient(_client);
        Products = new ProductsClient(_client);
        Quotes = new QuotesClient(_client);
        Returns = new ReturnsClient(_client);
        Subscriptions = new SubscriptionsClient(_client);
        Webhooks = new WebhooksClient(_client);
        Data = new DataClient(_client);
    }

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

    private static string GetFromEnvironmentOrThrow(string env, string message)
    {
        return Environment.GetEnvironmentVariable(env) ?? throw new Exception(message);
    }
}

using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Accounts;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "action": "account.getall",
              "result": "success",
              "page": 1,
              "limit": 50,
              "nextPage": 2,
              "total": 2,
              "accounts": [
                "aAB0cdefGHiJkL0m8n8OpQ",
                "rST2uv1wXy279zABCd_E2f"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/accounts")
                    .WithParam("email", "first.last@domain.com")
                    .WithParam("custom", "customKey")
                    .WithParam("global", "ab-Cd9e8F6ghiJ-Okl3M3n")
                    .WithParam("orderId", "aAB0cdefGHiJkL0m8n8OpQ")
                    .WithParam("orderReference", "ABC230906-7581-30108")
                    .WithParam("subscriptionId", "84a1bCDEf86g_-HijK_LMN")
                    .WithParam("products", "product-testing")
                    .WithParam("refunds", "true")
                    .WithParam("limit", "50")
                    .WithParam("page", "1")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Accounts.ListAsync(
            new ListAccountsRequest
            {
                Email = "first.last@domain.com",
                Custom = "customKey",
                Global = "ab-Cd9e8F6ghiJ-Okl3M3n",
                OrderId = "aAB0cdefGHiJkL0m8n8OpQ",
                OrderReference = "ABC230906-7581-30108",
                SubscriptionId = "84a1bCDEf86g_-HijK_LMN",
                Products = "product-testing",
                Refunds = "true",
                Limit = 50,
                Page = 1,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "action": "subscription.lookup",
              "result": "success",
              "page": 1,
              "limit": 50,
              "nextPage": 3,
              "total": 3,
              "subscriptions": [
                "1abc2DE_FGhIjKLm3NoPQR",
                "a12cD2-eFGhIjKLXn4OPq",
                "12cDfgHIjKLmNOPqRs_tUVa"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
                    .WithParam("accountId", "abCdE1FGH2Hij3KLMnOpqR")
                    .WithParam("begin", "2025-01-01")
                    .WithParam("end", "2025-12-31")
                    .WithParam("products", "product-12345")
                    .WithParam("page", "1")
                    .WithParam("limit", "50")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.ListAsync(
            new ListSubscriptionsRequest
            {
                AccountId = "abCdE1FGH2Hij3KLMnOpqR",
                Begin = new DateOnly(2025, 1, 1),
                End = new DateOnly(2025, 12, 31),
                Products = "product-12345",
                Page = 1,
                Limit = 50,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

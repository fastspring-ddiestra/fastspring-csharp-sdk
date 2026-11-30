using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Orders;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "action": "order.getall",
              "result": "success",
              "page": 1,
              "limit": 50,
              "nextPage": 2,
              "total": 2,
              "orders": [
                "abcDEFgHiJklM1N-3OP9q",
                "rST2uv1wXy279zABCd_E2f"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/orders")
                    .WithParam("begin", "2025-01-01")
                    .WithParam("end", "2025-01-31")
                    .WithParam("products", "furious-falcon")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Orders.ListAsync(
            new ListOrdersRequest
            {
                Begin = new DateOnly(2025, 1, 1),
                End = new DateOnly(2025, 1, 31),
                Products = "furious-falcon",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Orders;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "orders": [
                {
                  "order": "abcDEFgHiJklM1N-3OP9q"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "orders": [
                {
                  "action": "order.update",
                  "result": "success",
                  "order": "abcDEFgHiJklM1N-3OP9q"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/orders")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Orders.UpdateAsync(
            new UpdateOrderTagsRequest
            {
                Orders = new List<UpdateOrderTagsRequestOrdersItem>()
                {
                    new UpdateOrderTagsRequestOrdersItem { Order = "abcDEFgHiJklM1N-3OP9q" },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

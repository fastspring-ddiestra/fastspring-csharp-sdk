using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ConvertTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "id": "1665462758431",
              "currency": "USD",
              "expires": 1665549158235,
              "order": "order",
              "account": "abCdE1FGH2Hij3KLMnOpqR",
              "subtotal": 14.99,
              "items": [
                {
                  "product": "monthly-magazine",
                  "quantity": 1
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/1abc2DE_FGhIjKLm3NoPQR/convert")
                    .UsingPost()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.ConvertAsync(
            new ConvertSubscriptionsRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

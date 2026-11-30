using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RebillTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "subscription-id"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "subscription-id",
                  "action": "subscription.charge",
                  "result": "success",
                  "error": {
                    "subscription": "DECLINED",
                    "reasonCodeMessage": "Insufficient funds",
                    "retry": true
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/charge")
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

        var response = await Client.Subscriptions.RebillAsync(
            new ChargeSubscriptionRequest
            {
                Subscriptions = new List<ChargeSubscriptionRequestSubscriptionsItem>()
                {
                    new ChargeSubscriptionRequestSubscriptionsItem
                    {
                        Subscription = "subscription-id",
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

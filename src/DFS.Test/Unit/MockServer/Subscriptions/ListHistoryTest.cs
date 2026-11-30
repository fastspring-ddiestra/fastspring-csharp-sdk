using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListHistoryTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "currency": "USD",
              "timezone": "UTC",
              "changes": [
                {
                  "insertTimestamp": 1684378979000,
                  "subscriptionId": "aBCDE12fGH3iJkL4mNOpqr",
                  "siteId": "aBCDE12fGH",
                  "changeId": "AbC1D2eFGH34ijklmnopQrs",
                  "prorated": true,
                  "orderId": "AbC1D2eFGH34ijklmnopQrs",
                  "orderRef": "orderRef",
                  "itemType": "ADD_ON",
                  "itemId": "AbC1D2eFGH34ijklmnopQrs",
                  "itemProductPath": "document-viewer",
                  "itemProductDisplay": "Document Viewer",
                  "itemProductSku": "SKU-12345",
                  "changeType": "ADD_ON_REMOVE",
                  "changedFrom": "1",
                  "changedFromDisplay": "1",
                  "changedTo": "0",
                  "changedToDisplay": "0"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/1abc2DE_FGhIjKLm3NoPQR/history")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.ListHistoryAsync(
            new ListHistorySubscriptionsRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

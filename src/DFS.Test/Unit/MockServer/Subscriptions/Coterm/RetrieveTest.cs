using DFS.Subscriptions;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions.Coterm;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "action": "subscriptions.coterm.get",
              "result": "success",
              "coTermGroupId": "X_yZ1a2Bc3De4Fg5Hi6JkL",
              "displayName": "Example co-term group name",
              "account": "Mn7Op8Qr9St0Uv1Wx2Yz3A",
              "initialOrder": "JQVCfHTZTSSyyV4c2D20Iw",
              "nextPeriodDate": 1772496000000,
              "nextPeriodDateDisplay": "3/3/26",
              "nextPeriodDateDisplayISO8601": "2026-03-03",
              "groupingCriteria": {
                "interval": [
                  {
                    "unit": "MONTH",
                    "length": 1
                  }
                ],
                "currency": [
                  "USD"
                ],
                "paymentMethods": [
                  {
                    "type": "card",
                    "ending": "*4242 (USD)"
                  }
                ]
              },
              "subscriptions": [
                {
                  "subscription": "Qr5St6Uv7Wx8Yz9A0Bc1De",
                  "baseSubscriptionProduct": "furious-falcon-pro",
                  "baseSubscriptionProductDisplay": "Furious Falcon Pro",
                  "periodStartDate": 1770076800000,
                  "periodStartDateDisplay": "2/3/26",
                  "periodStartDateDisplayISO8601": "2026-02-03",
                  "nextPeriodDate": 1772496000000,
                  "nextPeriodDateDisplay": "3/3/26",
                  "nextPeriodDateDisplayISO8601": "2026-03-03",
                  "coTermStatus": "Executed",
                  "renewalAmount": "$100.00"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/coterm/X_yZ1a2Bc3De4Fg5Hi6JkL")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.Coterm.RetrieveAsync(
            new RetrieveCotermRequest { CotermGroupId = "X_yZ1a2Bc3De4Fg5Hi6JkL" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

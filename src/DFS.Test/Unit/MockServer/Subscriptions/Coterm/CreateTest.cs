using DFS.Subscriptions;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions.Coterm;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "accountId": "Mn7Op8Qr9St0Uv1Wx2Yz3A",
              "coTermGroup": {}
            }
            """;

        const string mockResponse = """
            {
              "action": "subscriptions.coterm.create",
              "result": "success",
              "accountId": "Mn7Op8Qr9St0Uv1Wx2Yz3A",
              "coTermGroup": {
                "coTermGroupId": "X_yZ1a2Bc3De4Fg5Hi6JkL",
                "displayName": "Example co-term group name",
                "groupingCriteria": [
                  {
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
                  }
                ],
                "subscriptions": [
                  {
                    "subscription": "Ab1C-DeFgH-iJ2K3l4MmNo",
                    "status": "Co-Termed"
                  }
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/coterm")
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

        var response = await Client.Subscriptions.Coterm.CreateAsync(
            new CreateCoTermGroupRequest
            {
                AccountId = "Mn7Op8Qr9St0Uv1Wx2Yz3A",
                CoTermGroup = new CreateCoTermGroupRequestCoTermGroup(),
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

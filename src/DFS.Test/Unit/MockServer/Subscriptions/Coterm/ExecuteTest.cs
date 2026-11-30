using DFS.Subscriptions;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions.Coterm;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ExecuteTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "action": "subscriptions.coterm.execute",
              "result": "success",
              "coTermGroupId": "X_yZ1a2Bc3De4Fg5Hi6JkL",
              "order": "JQVCfHTZTSSyyV4c2D20Iw",
              "prorated": true,
              "timezone": "UTC",
              "periodStartDate": 1770076800000,
              "periodStartDateDisplay": "2/3/26",
              "periodStartDateDisplayISO8601": "2026-02-03",
              "periodEndDate": 1772409600000,
              "periodEndDateDisplay": "3/2/26",
              "periodEndDateDisplayISO8601": "2026-03-02",
              "subscriptions": [
                "Ab1C-DeFgH-iJ2K3l4MmNo"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/coterm/X_yZ1a2Bc3De4Fg5Hi6JkL/execute")
                    .UsingPost()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.Coterm.ExecuteAsync(
            new ExecuteCotermRequest { CotermGroupId = "X_yZ1a2Bc3De4Fg5Hi6JkL" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

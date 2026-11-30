using DFS.Subscriptions;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions.Coterm;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class DeleteTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "action": "subscriptions.coterm.delete",
              "result": "success",
              "subscriptions": [
                {
                  "subscription": "Ab1C-DeFgH-iJ2K3l4MmNo",
                  "status": "Opted Out of Co-Terming"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/coterm/X_yZ1a2Bc3De4Fg5Hi6JkL")
                    .UsingDelete()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.Coterm.DeleteAsync(
            new DeleteCotermRequest { CotermGroupId = "X_yZ1a2Bc3De4Fg5Hi6JkL" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Accounts;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {}
            """;

        const string mockResponse = """
            {
              "id": "abcDEFgHiJklM1N-3OP9q",
              "account": "abcDEFgHiJklM1N-3OP9q",
              "action": "account.update",
              "result": "success",
              "accounts": [
                {
                  "id": "abcDEFgHiJklM1N-3OP9q",
                  "account": "abcDEFgHiJklM1N-3OP9q",
                  "action": "account.update",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/accounts/account_id")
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

        var response = await Client.Accounts.UpdateAsync(
            new UpdateOneAccountRequest { AccountId = "account_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

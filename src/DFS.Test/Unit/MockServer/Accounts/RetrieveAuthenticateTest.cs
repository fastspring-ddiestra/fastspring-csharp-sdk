using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Accounts;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveAuthenticateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "accounts": [
                {
                  "action": "account.authenticate.get",
                  "result": "success",
                  "account": "abcDEFgHiJklM1N-3OP9q",
                  "expires": "2024-09-17T15:15:35.366",
                  "url": "https://company.onfastspring.com/account/50HsQS1-QcOR3dzEF_rm3w/ydYUZOVrQ24"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/accounts/abcDEFgHiJklM1N-3OP9q/authenticate")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Accounts.RetrieveAuthenticateAsync(
            new RetrieveAuthenticateAccountsRequest { AccountId = "abcDEFgHiJklM1N-3OP9q" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

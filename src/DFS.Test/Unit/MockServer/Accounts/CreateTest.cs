using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Accounts;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "contact": {
                "first": "First",
                "last": "Last",
                "email": "first.last@domain.com"
              }
            }
            """;

        const string mockResponse = """
            {
              "account": "abcDEFgHiJklM1N-3OP9q",
              "id": "abcDEFgHiJklM1N-3OP9q",
              "action": "account.create",
              "result": "success"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/accounts")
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

        var response = await Client.Accounts.CreateAsync(
            new CreateOneAccountRequest
            {
                Contact = new CreateOneAccountRequestContact
                {
                    First = "First",
                    Last = "Last",
                    Email = "first.last@domain.com",
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

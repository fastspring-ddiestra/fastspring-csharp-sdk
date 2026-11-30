using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Webhooks;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateKeySecretTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "url": "https://example.com/webhook-endpoint",
              "hmacSecret": "newHmacSecret123456789"
            }
            """;

        const string mockResponse = """
            {
              "url": "https://example.com/webhook-endpoint",
              "action": "webhooks.update",
              "result": "success"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/webhooks/keys")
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

        var response = await Client.Webhooks.UpdateKeySecretAsync(
            new UpdateKeySecretWebhooksRequest
            {
                Url = "https://example.com/webhook-endpoint",
                HmacSecret = "newHmacSecret123456789",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

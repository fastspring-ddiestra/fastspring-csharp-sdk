using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Data.V1.Jobs;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            [
              {
                "id": "JOBABCDEFGHIJKLMNOPQRS1TUVWX",
                "status": "COMPLETE",
                "name": "RevenueReport",
                "created": "2025-01-01T12:10:01Z",
                "completeDate": "2025-01-01T12:11:01Z",
                "downloadUrl": "https://api.fastspring.com/data/v1/downloads/JOBABCDEFGHIJKLMNOPQRS1TUVWX",
                "notificationEmails": [
                  "jane.doe@example.com"
                ]
              },
              {
                "id": "JOBABCDEFGHIJKLMNOPQRS1TUVYZ",
                "status": "COMPLETE",
                "name": "SubscriptionReport",
                "created": "2025-01-01T12:12:01Z",
                "completeDate": "2025-01-01T12:13:01Z",
                "downloadUrl": "https://api.fastspring.com/data/v1/downloads/JOBABCDEFGHIJKLMNOPQRS1TUVYZ",
                "notificationEmails": [
                  "jane.doe@example.com"
                ]
              }
            ]
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/data/v1/jobs").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Data.V1.Jobs.ListAsync();
        JsonAssert.AreEqual(response, mockResponse);
    }
}

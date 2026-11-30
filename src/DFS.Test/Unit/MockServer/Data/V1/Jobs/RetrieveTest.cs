using DFS.Data.V1;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Data.V1.Jobs;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "id": "JOBABCDEFGHIJKLMNOPQRS1TUVWX",
              "status": "COMPLETE",
              "name": "RevenueReport",
              "created": "2025-01-01T12:11:01",
              "completeDate": "2025-01-01T12:12:35",
              "downloadUrl": "https://api.fastspring.com/data/v1/downloads/JOBABCDEFGHIJKLMNOPQRS1TUVWX",
              "notificationEmails": [
                "jane.doe@example.com"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/data/v1/jobs/JOBABCDEFGHIJKLMNOPQRS1TUVWX")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Data.V1.Jobs.RetrieveAsync(
            new RetrieveJobsRequest { JobId = "JOBABCDEFGHIJKLMNOPQRS1TUVWX" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

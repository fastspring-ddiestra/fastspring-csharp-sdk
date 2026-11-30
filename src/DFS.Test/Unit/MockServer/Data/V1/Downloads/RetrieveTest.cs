using DFS.Data.V1;
using DFS.Test.Unit.MockServer;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Data.V1.Downloads;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = "string";

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/data/v1/downloads/job_id")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Data.V1.Downloads.RetrieveAsync(
            new RetrieveDownloadsRequest { JobId = "job_id" }
        );
        Assert.That(response, Is.EqualTo(mockResponse));
    }
}

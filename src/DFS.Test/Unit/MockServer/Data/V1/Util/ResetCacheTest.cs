using DFS.Test.Unit.MockServer;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Data.V1.Util;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ResetCacheTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = "string";

        Server
            .Given(
                WireMock.RequestBuilders.Request.Create().WithPath("/data/v1/util/cache").UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Data.V1.Util.ResetCacheAsync();
        Assert.That(response, Is.EqualTo(mockResponse));
    }
}

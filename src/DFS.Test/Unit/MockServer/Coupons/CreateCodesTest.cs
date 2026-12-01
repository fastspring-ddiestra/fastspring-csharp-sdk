using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Coupons;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateCodesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "codes": [
                "SUMMER10",
                "SUMMER20",
                "SUMMER30"
              ]
            }
            """;

        const string mockResponse = """
            {
              "coupon": "summer-sale-2026",
              "codes": [
                "SUMMER10",
                "SUMMER20",
                "SUMMER30"
              ],
              "result": "success",
              "error": "Coupon does not exist."
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons/summer-sale-2026")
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

        var response = await Client.Coupons.CreateCodesAsync(
            new AddCodesRequest
            {
                CouponId = "summer-sale-2026",
                Codes = new List<string>() { "SUMMER10", "SUMMER20", "SUMMER30" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

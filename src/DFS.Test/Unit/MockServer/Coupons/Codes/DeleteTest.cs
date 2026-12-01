using DFS.Coupons;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Coupons.Codes;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class DeleteTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "coupon": "summer-sale-2026",
              "codes deleted": [
                "SUMMER10",
                "SUMMER20",
                "SUMMER30"
              ],
              "action": "delete coupon codes",
              "result": "success",
              "error": "Coupon does not exist."
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons/summer-sale-2026/codes")
                    .UsingDelete()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Coupons.Codes.DeleteAsync(
            new DeleteCodesRequest { CouponId = "summer-sale-2026" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

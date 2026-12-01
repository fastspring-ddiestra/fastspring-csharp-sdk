using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Coupons;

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
              "action": "delete coupon",
              "result": "success",
              "error": "Coupon does not exist."
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons/summer-sale-2026")
                    .UsingDelete()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Coupons.DeleteAsync(
            new DeleteCouponsRequest { CouponId = "summer-sale-2026" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

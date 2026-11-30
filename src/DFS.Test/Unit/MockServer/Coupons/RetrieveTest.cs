using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Coupons;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "coupon": "new-subscriber-offer",
              "discount": {
                "hasMultipleDiscounts": false,
                "discounts": [
                  {
                    "percent": 50,
                    "amount": {
                      "USD": 10,
                      "EUR": 9,
                      "GBP": 8
                    },
                    "products": [
                      "pro-plan-annual"
                    ],
                    "discountPeriodCount": 3,
                    "applyDiscountImmediately": true
                  }
                ],
                "type": "percent",
                "percent": 50,
                "amount": {
                  "USD": 10,
                  "EUR": 9,
                  "GBP": 8
                }
              },
              "discountPeriodCount": 3,
              "applyDiscountImmediately": true,
              "combine": false,
              "orderLevelDiscount": true,
              "reason": {
                "en": "50% off for your first 3 months"
              },
              "limit": "500",
              "available": {
                "start": "2026-06-01",
                "end": "2026-08-31"
              },
              "codes": [
                "NEWSUB50"
              ],
              "products": [
                "pro-plan-monthly",
                "pro-plan-annual"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons/summer-sale-2026")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Coupons.RetrieveAsync(
            new RetrieveCouponsRequest { CouponId = "summer-sale-2026" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "coupon": "summer-sale-2026",
              "discount": {
                "hasMultipleDiscounts": false,
                "discounts": [
                  {
                    "percent": 50,
                    "amount": {
                      "USD": 10,
                      "EUR": 9,
                      "GBP": 8
                    },
                    "products": [
                      "pro-plan-annual"
                    ],
                    "discountPeriodCount": 3,
                    "applyDiscountImmediately": true
                  }
                ],
                "type": "flat",
                "percent": 25,
                "amount": {
                  "USD": 10,
                  "EUR": 9,
                  "GBP": 8
                }
              },
              "discountPeriodCount": 1,
              "applyDiscountImmediately": true,
              "combine": true,
              "orderLevelDiscount": true,
              "reason": {
                "en": "Summer Sale — $10 off your order"
              },
              "limit": "500",
              "available": {
                "start": "2026-06-01",
                "end": "2026-08-31"
              },
              "codes": [
                "SUMMER10"
              ],
              "products": [
                "pro-plan-monthly",
                "pro-plan-annual"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons/summer-sale-2026")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Coupons.RetrieveAsync(
            new RetrieveCouponsRequest { CouponId = "summer-sale-2026" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_3()
    {
        const string mockResponse = """
            {
              "coupon": "annual-upgrade-promo",
              "discount": {
                "hasMultipleDiscounts": true,
                "discounts": [
                  {
                    "type": "percent",
                    "percent": 50,
                    "amount": {
                      "USD": 10,
                      "EUR": 9,
                      "GBP": 8
                    },
                    "products": [
                      "pro-plan-annual"
                    ],
                    "discountPeriodCount": 3,
                    "applyDiscountImmediately": true
                  },
                  {
                    "type": "percent",
                    "percent": 25,
                    "amount": {
                      "USD": 10,
                      "EUR": 9,
                      "GBP": 8
                    },
                    "products": [
                      "pro-plan-monthly"
                    ],
                    "discountPeriodCount": 6,
                    "applyDiscountImmediately": false
                  }
                ],
                "type": "percent",
                "percent": 25,
                "amount": {
                  "USD": 10,
                  "EUR": 9,
                  "GBP": 8
                }
              },
              "discountPeriodCount": 3,
              "applyDiscountImmediately": true,
              "combine": false,
              "orderLevelDiscount": true,
              "reason": {
                "en": "Upgrade and save"
              },
              "limit": "",
              "available": {
                "start": "2026-06-01",
                "end": "2026-08-31"
              },
              "codes": [
                "ANNUAL50",
                "ANNUAL25"
              ],
              "products": [
                "pro-plan-annual",
                "pro-plan-monthly"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons/summer-sale-2026")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Coupons.RetrieveAsync(
            new RetrieveCouponsRequest { CouponId = "summer-sale-2026" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

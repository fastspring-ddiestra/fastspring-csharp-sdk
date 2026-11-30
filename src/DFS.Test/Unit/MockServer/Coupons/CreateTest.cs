using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Coupons;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "coupon": "summer-sale-2026",
              "orderLevelDiscount": true,
              "discount": {
                "type": "flat",
                "amount": {
                  "USD": 10,
                  "EUR": 9,
                  "GBP": 8
                }
              },
              "reason": {
                "en": "Summer Sale — $10 off your order"
              },
              "limit": 500,
              "available": {
                "start": "2026-06-01",
                "end": "2026-08-31"
              },
              "codes": [
                "SUMMER10"
              ]
            }
            """;

        const string mockResponse = """
            {
              "result": "success",
              "coupon": "summer-sale-2026",
              "action": "coupon.create"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons")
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

        var response = await Client.Coupons.CreateAsync(
            new CouponRequest
            {
                Coupon = "summer-sale-2026",
                OrderLevelDiscount = true,
                Discount = new DiscountConfig
                {
                    Type = DiscountConfigType.Flat,
                    Amount = new DiscountConfigAmount
                    {
                        Usd = 10f,
                        Eur = 9f,
                        Gbp = 8f,
                    },
                },
                Reason = new CouponRequestReason { En = "Summer Sale — $10 off your order" },
                Limit = 500,
                Available = new Availability { Start = "2026-06-01", End = "2026-08-31" },
                Codes = new List<string>() { "SUMMER10" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "coupon": "new-subscriber-offer",
              "orderLevelDiscount": false,
              "discount": {
                "type": "percent",
                "percent": 50
              },
              "discountPeriodCount": 3,
              "applyDiscountImmediately": true,
              "combine": false,
              "reason": {
                "en": "50% off for your first 3 months"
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

        const string mockResponse = """
            {
              "result": "success",
              "coupon": "summer-sale-2026",
              "action": "coupon.create"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons")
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

        var response = await Client.Coupons.CreateAsync(
            new CouponRequest
            {
                Coupon = "new-subscriber-offer",
                OrderLevelDiscount = false,
                Discount = new DiscountConfig { Type = DiscountConfigType.Percent, Percent = 50 },
                DiscountPeriodCount = 3,
                ApplyDiscountImmediately = true,
                Combine = false,
                Reason = new CouponRequestReason { En = "50% off for your first 3 months" },
                Codes = new List<string>() { "NEWSUB50" },
                Products = new List<string>() { "pro-plan-monthly", "pro-plan-annual" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_3()
    {
        const string requestJson = """
            {
              "coupon": "annual-upgrade-promo",
              "orderLevelDiscount": false,
              "hasMultiDiscount": true,
              "discounts": [
                {
                  "type": "percent",
                  "percent": 50,
                  "products": [
                    "pro-plan-annual"
                  ],
                  "discountPeriodCount": 3,
                  "applyDiscountImmediately": true
                },
                {
                  "type": "percent",
                  "percent": 25,
                  "products": [
                    "pro-plan-monthly"
                  ],
                  "discountPeriodCount": 6,
                  "applyDiscountImmediately": false
                }
              ],
              "combine": false,
              "reason": {
                "en": "Upgrade and save"
              },
              "codes": [
                "ANNUAL50",
                "ANNUAL25"
              ]
            }
            """;

        const string mockResponse = """
            {
              "result": "success",
              "coupon": "summer-sale-2026",
              "action": "coupon.create"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons")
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

        var response = await Client.Coupons.CreateAsync(
            new CouponRequest
            {
                Coupon = "annual-upgrade-promo",
                OrderLevelDiscount = false,
                HasMultiDiscount = true,
                Discounts = new List<MultiDiscountTier>()
                {
                    new MultiDiscountTier
                    {
                        Type = MultiDiscountTierType.Percent,
                        Percent = 50,
                        Products = new List<string>() { "pro-plan-annual" },
                        DiscountPeriodCount = 3,
                        ApplyDiscountImmediately = true,
                    },
                    new MultiDiscountTier
                    {
                        Type = MultiDiscountTierType.Percent,
                        Percent = 25,
                        Products = new List<string>() { "pro-plan-monthly" },
                        DiscountPeriodCount = 6,
                        ApplyDiscountImmediately = false,
                    },
                },
                Combine = false,
                Reason = new CouponRequestReason { En = "Upgrade and save" },
                Codes = new List<string>() { "ANNUAL50", "ANNUAL25" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_4()
    {
        const string requestJson = """
            {
              "coupon": "summer-sale-2026",
              "orderLevelDiscount": true,
              "discount": {
                "type": "flat",
                "amount": {
                  "USD": 10,
                  "EUR": 9,
                  "GBP": 8
                }
              },
              "reason": {
                "en": "Summer Sale — $10 off your order"
              },
              "limit": 500,
              "available": {
                "start": "2026-06-01",
                "end": "2026-08-31"
              },
              "codes": [
                "SUMMER10"
              ]
            }
            """;

        const string mockResponse = """
            {
              "result": "success",
              "coupon": "summer-sale-2026",
              "action": "coupon.create"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons")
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

        var response = await Client.Coupons.CreateAsync(
            new CouponRequest
            {
                Coupon = "summer-sale-2026",
                OrderLevelDiscount = true,
                Discount = new DiscountConfig
                {
                    Type = DiscountConfigType.Flat,
                    Amount = new DiscountConfigAmount
                    {
                        Usd = 10f,
                        Eur = 9f,
                        Gbp = 8f,
                    },
                },
                Reason = new CouponRequestReason { En = "Summer Sale — $10 off your order" },
                Limit = 500,
                Available = new Availability { Start = "2026-06-01", End = "2026-08-31" },
                Codes = new List<string>() { "SUMMER10" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_5()
    {
        const string requestJson = """
            {
              "coupon": "summer-sale-2026",
              "orderLevelDiscount": true,
              "discount": {
                "type": "flat",
                "amount": {
                  "USD": 10,
                  "EUR": 9,
                  "GBP": 8
                }
              },
              "reason": {
                "en": "Summer Sale — $10 off your order"
              },
              "limit": 500,
              "available": {
                "start": "2026-06-01",
                "end": "2026-08-31"
              },
              "codes": [
                "SUMMER10"
              ]
            }
            """;

        const string mockResponse = """
            {
              "result": "success",
              "coupon": "summer-sale-2026",
              "action": "coupon.create"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons")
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

        var response = await Client.Coupons.CreateAsync(
            new CouponRequest
            {
                Coupon = "summer-sale-2026",
                OrderLevelDiscount = true,
                Discount = new DiscountConfig
                {
                    Type = DiscountConfigType.Flat,
                    Amount = new DiscountConfigAmount
                    {
                        Usd = 10f,
                        Eur = 9f,
                        Gbp = 8f,
                    },
                },
                Reason = new CouponRequestReason { En = "Summer Sale — $10 off your order" },
                Limit = 500,
                Available = new Availability { Start = "2026-06-01", End = "2026-08-31" },
                Codes = new List<string>() { "SUMMER10" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_6()
    {
        const string requestJson = """
            {
              "coupon": "summer-sale-2026",
              "orderLevelDiscount": true,
              "discount": {
                "type": "flat",
                "amount": {
                  "USD": 10,
                  "EUR": 9,
                  "GBP": 8
                }
              },
              "reason": {
                "en": "Summer Sale — $10 off your order"
              },
              "limit": 500,
              "available": {
                "start": "2026-06-01",
                "end": "2026-08-31"
              },
              "codes": [
                "SUMMER10"
              ]
            }
            """;

        const string mockResponse = """
            {
              "result": "error",
              "coupon": "summer-sale-2026",
              "action": "coupon.create",
              "error": "Invalid coupon code SUMMER@10"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons")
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

        var response = await Client.Coupons.CreateAsync(
            new CouponRequest
            {
                Coupon = "summer-sale-2026",
                OrderLevelDiscount = true,
                Discount = new DiscountConfig
                {
                    Type = DiscountConfigType.Flat,
                    Amount = new DiscountConfigAmount
                    {
                        Usd = 10f,
                        Eur = 9f,
                        Gbp = 8f,
                    },
                },
                Reason = new CouponRequestReason { En = "Summer Sale — $10 off your order" },
                Limit = 500,
                Available = new Availability { Start = "2026-06-01", End = "2026-08-31" },
                Codes = new List<string>() { "SUMMER10" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_7()
    {
        const string requestJson = """
            {
              "coupon": "summer-sale-2026",
              "orderLevelDiscount": true,
              "discount": {
                "type": "flat",
                "amount": {
                  "USD": 10,
                  "EUR": 9,
                  "GBP": 8
                }
              },
              "reason": {
                "en": "Summer Sale — $10 off your order"
              },
              "limit": 500,
              "available": {
                "start": "2026-06-01",
                "end": "2026-08-31"
              },
              "codes": [
                "SUMMER10"
              ]
            }
            """;

        const string mockResponse = """
            {
              "result": "error",
              "coupon": "summer-sale-2026",
              "action": "coupon.create",
              "error": "Invalid coupon code SUMMER@10"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coupons")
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

        var response = await Client.Coupons.CreateAsync(
            new CouponRequest
            {
                Coupon = "summer-sale-2026",
                OrderLevelDiscount = true,
                Discount = new DiscountConfig
                {
                    Type = DiscountConfigType.Flat,
                    Amount = new DiscountConfigAmount
                    {
                        Usd = 10f,
                        Eur = 9f,
                        Gbp = 8f,
                    },
                },
                Reason = new CouponRequestReason { En = "Summer Sale — $10 off your order" },
                Limit = 500,
                Available = new Availability { Start = "2026-06-01", End = "2026-08-31" },
                Codes = new List<string>() { "SUMMER10" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

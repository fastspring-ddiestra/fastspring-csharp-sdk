using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using global::System.Globalization;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "product": "new-monthly-subscription",
                  "quantity": 1,
                  "coupons": [
                    "coupon_code"
                  ],
                  "prorate": true
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Product = "new-monthly-subscription",
                        Quantity = 1,
                        Coupons = new List<string>() { "coupon_code" },
                        Prorate = true,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "product": "subscription-product-1",
                  "quantity": 1,
                  "next": "2024-04-04T00:00:00.000Z",
                  "end": "2025-12-31",
                  "coupons": [
                    "valid_coupon_code"
                  ],
                  "prorate": false
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Product = "subscription-product-1",
                        Quantity = 1,
                        Next = DateTime.Parse(
                            "2024-04-04T00:00:00.000Z",
                            null,
                            DateTimeStyles.AdjustToUniversal
                        ),
                        End = new DateOnly(2025, 12, 31),
                        Coupons = new List<string>() { "valid_coupon_code" },
                        Prorate = false,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_3()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "pricing": {
                    "price": {
                      "USD": 10
                    }
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Pricing = new UpdateSubscriptionsRequestSubscriptionsItemPricing
                        {
                            Price = new UpdateSubscriptionsRequestSubscriptionsItemPricingPrice
                            {
                                Usd = 10,
                            },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_4()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "pricing": {
                    "price": {
                      "USD": 10
                    },
                    "discount": {
                      "type": "amount",
                      "amount": 3.5,
                      "duration": "all"
                    }
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Pricing = new UpdateSubscriptionsRequestSubscriptionsItemPricing
                        {
                            Price = new UpdateSubscriptionsRequestSubscriptionsItemPricingPrice
                            {
                                Usd = 10,
                            },
                            Discount = new DiscountSubscription
                            {
                                Type = DiscountSubscriptionType.Amount,
                                Amount = 3.5,
                                Duration = "all",
                            },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_5()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "pricing": {
                    "price": {
                      "USD": 9.95
                    },
                    "discount": {
                      "type": "percent",
                      "percentage": 5,
                      "duration": "2"
                    }
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Pricing = new UpdateSubscriptionsRequestSubscriptionsItemPricing
                        {
                            Price = new UpdateSubscriptionsRequestSubscriptionsItemPricingPrice
                            {
                                Usd = 9.95,
                            },
                            Discount = new DiscountSubscription
                            {
                                Type = DiscountSubscriptionType.Percent,
                                Percentage = 5,
                                Duration = "2",
                            },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_6()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "subscription-id",
                  "prorate": true,
                  "preview": true
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "subscription-id",
                        Prorate = true,
                        Preview = true,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_7()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "addons": [
                    {
                      "product": "add-on-product-path",
                      "quantity": 20,
                      "pricing": {
                        "price": {
                          "USD": 5
                        }
                      }
                    }
                  ],
                  "prorate": true
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Addons = new List<UpdateSubscriptionsRequestSubscriptionsItemAddonsItem>()
                        {
                            new UpdateSubscriptionsRequestSubscriptionsItemAddonsItem
                            {
                                Product = "add-on-product-path",
                                Quantity = 20,
                                Pricing =
                                    new UpdateSubscriptionsRequestSubscriptionsItemAddonsItemPricing
                                    {
                                        Price =
                                            new UpdateSubscriptionsRequestSubscriptionsItemAddonsItemPricingPrice
                                            {
                                                Usd = 5,
                                            },
                                    },
                            },
                        },
                        Prorate = true,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_8()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "addons": [
                    {
                      "product": "existing-add-on-product-being-removed",
                      "quantity": 0
                    }
                  ],
                  "prorate": false
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Addons = new List<UpdateSubscriptionsRequestSubscriptionsItemAddonsItem>()
                        {
                            new UpdateSubscriptionsRequestSubscriptionsItemAddonsItem
                            {
                                Product = "existing-add-on-product-being-removed",
                                Quantity = 0,
                            },
                        },
                        Prorate = false,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_9()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_10()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "manualRenew": true
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        ManualRenew = true,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_11()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "end": "2025-12-31",
                  "isEndDateSet": true,
                  "remainingPeriods": 4
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        End = new DateOnly(2025, 12, 31),
                        IsEndDateSet = true,
                        RemainingPeriods = 4,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_12()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_13()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "taxExemptId": "tax-exempt-id"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        TaxExemptId = "tax-exempt-id",
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_14()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "taxExemptId": ""
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        TaxExemptId = "",
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_15()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "product": "new-monthly-subscription",
                  "quantity": 1,
                  "coupons": [
                    "coupon_code"
                  ],
                  "prorate": true
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Product = "new-monthly-subscription",
                        Quantity = 1,
                        Coupons = new List<string>() { "coupon_code" },
                        Prorate = true,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_16()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "product": "new-monthly-subscription",
                  "quantity": 1,
                  "coupons": [
                    "coupon_code"
                  ],
                  "prorate": true
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "add-on-subscription",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-01T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-30T00:00:00.000Z",
                    "previousRemainingDays": 29,
                    "periodPastDays": 1,
                    "nextRemainingDays": 29,
                    "regularPeriod": {
                      "unit": "MONTH",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 410,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 205,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 6.83,
                    "creditAmount": 198.17,
                    "proratedAmount": 396.34,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Product = "new-monthly-subscription",
                        Quantity = 1,
                        Coupons = new List<string>() { "coupon_code" },
                        Prorate = true,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_17()
    {
        const string requestJson = """
            {
              "subscriptions": [
                {
                  "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                  "product": "new-monthly-subscription",
                  "quantity": 1,
                  "coupons": [
                    "coupon_code"
                  ],
                  "prorate": true
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscriptions": [
                {
                  "subscription": "athBG1DPTFuOcw0iwPwi4A",
                  "action": "subscription.update",
                  "result": "success",
                  "prorated": true,
                  "proration": {
                    "productPath": "japan-sub",
                    "currency": "USD",
                    "nextPeriodStartDate": "2025-11-03T00:00:00.000Z",
                    "nextPeriodEndDate": "2025-11-09T00:00:00.000Z",
                    "previousRemainingDays": 30,
                    "periodPastDays": 0,
                    "nextRemainingDays": 7,
                    "regularPeriod": {
                      "unit": "WEEK",
                      "unitCount": 1
                    },
                    "nextPricePerPeriod": {
                      "amount": 10,
                      "period": {
                        "count": 1,
                        "unit": "week"
                      }
                    },
                    "previousPricePerPeriod": {
                      "amount": 100,
                      "period": {
                        "count": 1,
                        "unit": "month"
                      }
                    },
                    "utilizedAmount": 0,
                    "creditAmount": 198.17,
                    "proratedAmount": 10,
                    "chargeAmount": 198.17,
                    "prorateAdjustment": 100,
                    "refundAmount": 90
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions")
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

        var response = await Client.Subscriptions.UpdateAsync(
            new UpdateSubscriptionsRequest
            {
                Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
                {
                    new UpdateSubscriptionsRequestSubscriptionsItem
                    {
                        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                        Product = "new-monthly-subscription",
                        Quantity = 1,
                        Coupons = new List<string>() { "coupon_code" },
                        Prorate = true,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

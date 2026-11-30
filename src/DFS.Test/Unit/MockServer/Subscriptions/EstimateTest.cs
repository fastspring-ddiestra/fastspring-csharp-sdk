using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class EstimateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "product": "hulu",
              "quantity": 1,
              "pricing": {
                "price": {
                  "USD": 50,
                  "EUR": 45
                }
              },
              "addons": [
                {
                  "product": "extra-storage",
                  "quantity": 2,
                  "pricing": {
                    "price": {
                      "USD": 5,
                      "EUR": 4.5
                    }
                  }
                }
              ],
              "prorate": true,
              "coupons": [
                "20AMOFF"
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "currency": "USD",
              "timezone": "UTC",
              "periodStartDate": 1679961600000,
              "periodStartDateDisplay": "12/31/25",
              "periodStartDateDisplayISO8601": "2025-01-01",
              "periodEndDate": 1682553600000,
              "periodEndDateDisplay": "12/31/25",
              "periodEndDateDisplayISO8601": "2025-12-31",
              "isProratable": true,
              "prorationStatus": "The subscription is either currently on, or has passed the re-bill and can't be prorated.",
              "endDate": "endDate",
              "endDateDisplay": "endDateDisplay",
              "endDateDisplayISO8601": "endDateDisplayISO8601",
              "remainingPeriods": -1,
              "nextChargeDate": 1682640000000,
              "nextChargeDateDisplay": "4/28/23",
              "nextChargeDateDisplayISO8601": "2025-01-08",
              "discountTotals": {
                "productLevelDiscountTotal": 0,
                "productLevelDiscountTotalDisplay": "$0.00",
                "couponLevelDiscountTotal": 0,
                "couponLevelDiscountTotalDisplay": "$0.00"
              },
              "currentPlan": {
                "display": "Basic",
                "product": "basic",
                "billingFrequency": "1 month",
                "price": 200,
                "priceDisplay": "$200.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 200,
                "subtotalDisplay": "$200.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 200,
                "totalDisplay": "$200.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1679961600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-01-01",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 200,
                "subscriptionSubtotalDisplay": "$200.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 200,
                "subscriptionTotalDisplay": "$200.00",
                "subscriptionProratedCredit": 200,
                "subscriptionProratedCreditDisplay": "$200.00"
              },
              "proposedPlan": {
                "display": "Premium",
                "product": "premium",
                "billingFrequency": "1 month",
                "price": 300,
                "priceDisplay": "$300.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 300,
                "subtotalDisplay": "$300.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 300,
                "totalDisplay": "$300.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1682553600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-12-31",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotal": 100,
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 300,
                "subscriptionSubtotalDisplay": "$300.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 300,
                "subscriptionTotalDisplay": "$300.00",
                "subscriptionProratedCharge": 300,
                "subscriptionProratedChargeDisplay": "$300.00"
              },
              "amountDue": {
                "prorationSubtotal": 100,
                "prorationSubtotalDisplay": "$100.00",
                "prorationTax": 0,
                "prorationTaxDisplay": "$0.00",
                "totalAmountDue": 100,
                "totalAmountDueDisplay": "$100.00",
                "nextChargeDate": 1682640000000,
                "nextChargeDateDisplay": "4/28/23",
                "nextChargeDateDisplayISO8601": "2025-01-08",
                "nextChargeAmount": 300,
                "nextChargeAmountDisplay": "$300.00"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/estimate")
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

        var response = await Client.Subscriptions.EstimateAsync(
            new EstimateSubscriptionsRequest
            {
                Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                Product = "hulu",
                Quantity = 1,
                Pricing = new EstimateSubscriptionsRequestPricing
                {
                    Price = new EstimateSubscriptionsRequestPricingPrice { Usd = 50, Eur = 45 },
                },
                Addons = new List<EstimateSubscriptionsRequestAddonsItem>()
                {
                    new EstimateSubscriptionsRequestAddonsItem
                    {
                        Product = "extra-storage",
                        Quantity = 2,
                        Pricing = new EstimateSubscriptionsRequestAddonsItemPricing
                        {
                            Price = new EstimateSubscriptionsRequestAddonsItemPricingPrice
                            {
                                Usd = 5,
                                Eur = 4.5,
                            },
                        },
                    },
                },
                Prorate = true,
                Coupons = new List<string>() { "20AMOFF" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "product": "premium"
            }
            """;

        const string mockResponse = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "currency": "USD",
              "timezone": "UTC",
              "periodStartDate": 1679961600000,
              "periodStartDateDisplay": "12/31/25",
              "periodStartDateDisplayISO8601": "2025-01-01",
              "periodEndDate": 1682553600000,
              "periodEndDateDisplay": "12/31/25",
              "periodEndDateDisplayISO8601": "2025-12-31",
              "isProratable": true,
              "prorationStatus": "The subscription is either currently on, or has passed the re-bill and can't be prorated.",
              "endDate": "endDate",
              "endDateDisplay": "endDateDisplay",
              "endDateDisplayISO8601": "endDateDisplayISO8601",
              "remainingPeriods": -1,
              "nextChargeDate": 1682640000000,
              "nextChargeDateDisplay": "4/28/23",
              "nextChargeDateDisplayISO8601": "2025-01-08",
              "discountTotals": {
                "productLevelDiscountTotal": 0,
                "productLevelDiscountTotalDisplay": "$0.00",
                "couponLevelDiscountTotal": 0,
                "couponLevelDiscountTotalDisplay": "$0.00"
              },
              "currentPlan": {
                "display": "Basic",
                "product": "basic",
                "billingFrequency": "1 month",
                "price": 200,
                "priceDisplay": "$200.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 200,
                "subtotalDisplay": "$200.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 200,
                "totalDisplay": "$200.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1679961600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-01-01",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 200,
                "subscriptionSubtotalDisplay": "$200.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 200,
                "subscriptionTotalDisplay": "$200.00",
                "subscriptionProratedCredit": 200,
                "subscriptionProratedCreditDisplay": "$200.00"
              },
              "proposedPlan": {
                "display": "Premium",
                "product": "premium",
                "billingFrequency": "1 month",
                "price": 300,
                "priceDisplay": "$300.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 300,
                "subtotalDisplay": "$300.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 300,
                "totalDisplay": "$300.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1682553600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-12-31",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotal": 100,
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 300,
                "subscriptionSubtotalDisplay": "$300.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 300,
                "subscriptionTotalDisplay": "$300.00",
                "subscriptionProratedCharge": 300,
                "subscriptionProratedChargeDisplay": "$300.00"
              },
              "amountDue": {
                "prorationSubtotal": 100,
                "prorationSubtotalDisplay": "$100.00",
                "prorationTax": 0,
                "prorationTaxDisplay": "$0.00",
                "totalAmountDue": 100,
                "totalAmountDueDisplay": "$100.00",
                "nextChargeDate": 1682640000000,
                "nextChargeDateDisplay": "4/28/23",
                "nextChargeDateDisplayISO8601": "2025-01-08",
                "nextChargeAmount": 300,
                "nextChargeAmountDisplay": "$300.00"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/estimate")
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

        var response = await Client.Subscriptions.EstimateAsync(
            new EstimateSubscriptionsRequest
            {
                Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                Product = "premium",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_3()
    {
        const string requestJson = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "product": "basic"
            }
            """;

        const string mockResponse = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "currency": "USD",
              "timezone": "UTC",
              "periodStartDate": 1679961600000,
              "periodStartDateDisplay": "12/31/25",
              "periodStartDateDisplayISO8601": "2025-01-01",
              "periodEndDate": 1682553600000,
              "periodEndDateDisplay": "12/31/25",
              "periodEndDateDisplayISO8601": "2025-12-31",
              "isProratable": true,
              "prorationStatus": "The subscription is either currently on, or has passed the re-bill and can't be prorated.",
              "endDate": "endDate",
              "endDateDisplay": "endDateDisplay",
              "endDateDisplayISO8601": "endDateDisplayISO8601",
              "remainingPeriods": -1,
              "nextChargeDate": 1682640000000,
              "nextChargeDateDisplay": "4/28/23",
              "nextChargeDateDisplayISO8601": "2025-01-08",
              "discountTotals": {
                "productLevelDiscountTotal": 0,
                "productLevelDiscountTotalDisplay": "$0.00",
                "couponLevelDiscountTotal": 0,
                "couponLevelDiscountTotalDisplay": "$0.00"
              },
              "currentPlan": {
                "display": "Basic",
                "product": "basic",
                "billingFrequency": "1 month",
                "price": 200,
                "priceDisplay": "$200.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 200,
                "subtotalDisplay": "$200.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 200,
                "totalDisplay": "$200.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1679961600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-01-01",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 200,
                "subscriptionSubtotalDisplay": "$200.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 200,
                "subscriptionTotalDisplay": "$200.00",
                "subscriptionProratedCredit": 200,
                "subscriptionProratedCreditDisplay": "$200.00"
              },
              "proposedPlan": {
                "display": "Premium",
                "product": "premium",
                "billingFrequency": "1 month",
                "price": 300,
                "priceDisplay": "$300.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 300,
                "subtotalDisplay": "$300.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 300,
                "totalDisplay": "$300.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1682553600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-12-31",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotal": 100,
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 300,
                "subscriptionSubtotalDisplay": "$300.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 300,
                "subscriptionTotalDisplay": "$300.00",
                "subscriptionProratedCharge": 300,
                "subscriptionProratedChargeDisplay": "$300.00"
              },
              "amountDue": {
                "prorationSubtotal": 100,
                "prorationSubtotalDisplay": "$100.00",
                "prorationTax": 0,
                "prorationTaxDisplay": "$0.00",
                "totalAmountDue": 100,
                "totalAmountDueDisplay": "$100.00",
                "nextChargeDate": 1682640000000,
                "nextChargeDateDisplay": "4/28/23",
                "nextChargeDateDisplayISO8601": "2025-01-08",
                "nextChargeAmount": 300,
                "nextChargeAmountDisplay": "$300.00"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/estimate")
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

        var response = await Client.Subscriptions.EstimateAsync(
            new EstimateSubscriptionsRequest
            {
                Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                Product = "basic",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_4()
    {
        const string requestJson = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "addons": [
                {
                  "product": "all-access+radio+podcasts+articles",
                  "quantity": 4
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "currency": "USD",
              "timezone": "UTC",
              "periodStartDate": 1679961600000,
              "periodStartDateDisplay": "12/31/25",
              "periodStartDateDisplayISO8601": "2025-01-01",
              "periodEndDate": 1682553600000,
              "periodEndDateDisplay": "12/31/25",
              "periodEndDateDisplayISO8601": "2025-12-31",
              "isProratable": true,
              "prorationStatus": "The subscription is either currently on, or has passed the re-bill and can't be prorated.",
              "endDate": "endDate",
              "endDateDisplay": "endDateDisplay",
              "endDateDisplayISO8601": "endDateDisplayISO8601",
              "remainingPeriods": -1,
              "nextChargeDate": 1682640000000,
              "nextChargeDateDisplay": "4/28/23",
              "nextChargeDateDisplayISO8601": "2025-01-08",
              "discountTotals": {
                "productLevelDiscountTotal": 0,
                "productLevelDiscountTotalDisplay": "$0.00",
                "couponLevelDiscountTotal": 0,
                "couponLevelDiscountTotalDisplay": "$0.00"
              },
              "currentPlan": {
                "display": "Basic",
                "product": "basic",
                "billingFrequency": "1 month",
                "price": 200,
                "priceDisplay": "$200.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 200,
                "subtotalDisplay": "$200.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 200,
                "totalDisplay": "$200.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1679961600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-01-01",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 200,
                "subscriptionSubtotalDisplay": "$200.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 200,
                "subscriptionTotalDisplay": "$200.00",
                "subscriptionProratedCredit": 200,
                "subscriptionProratedCreditDisplay": "$200.00"
              },
              "proposedPlan": {
                "display": "Premium",
                "product": "premium",
                "billingFrequency": "1 month",
                "price": 300,
                "priceDisplay": "$300.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 300,
                "subtotalDisplay": "$300.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 300,
                "totalDisplay": "$300.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1682553600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-12-31",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotal": 100,
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 300,
                "subscriptionSubtotalDisplay": "$300.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 300,
                "subscriptionTotalDisplay": "$300.00",
                "subscriptionProratedCharge": 300,
                "subscriptionProratedChargeDisplay": "$300.00"
              },
              "amountDue": {
                "prorationSubtotal": 100,
                "prorationSubtotalDisplay": "$100.00",
                "prorationTax": 0,
                "prorationTaxDisplay": "$0.00",
                "totalAmountDue": 100,
                "totalAmountDueDisplay": "$100.00",
                "nextChargeDate": 1682640000000,
                "nextChargeDateDisplay": "4/28/23",
                "nextChargeDateDisplayISO8601": "2025-01-08",
                "nextChargeAmount": 300,
                "nextChargeAmountDisplay": "$300.00"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/estimate")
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

        var response = await Client.Subscriptions.EstimateAsync(
            new EstimateSubscriptionsRequest
            {
                Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                Addons = new List<EstimateSubscriptionsRequestAddonsItem>()
                {
                    new EstimateSubscriptionsRequestAddonsItem
                    {
                        Product = "all-access+radio+podcasts+articles",
                        Quantity = 4,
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
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "quantity": 3,
              "pricing": {
                "price": {
                  "USD": 700,
                  "EUR": 630
                }
              },
              "addons": [
                {
                  "product": "widget-enterprise-gold-addon",
                  "quantity": 5,
                  "pricing": {
                    "price": {
                      "USD": 275
                    }
                  }
                },
                {
                  "product": "widget-enterprise-platinum-addon",
                  "quantity": 5,
                  "pricing": {
                    "discount": {
                      "type": "percent",
                      "percentage": 10
                    }
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "currency": "USD",
              "timezone": "UTC",
              "periodStartDate": 1679961600000,
              "periodStartDateDisplay": "12/31/25",
              "periodStartDateDisplayISO8601": "2025-01-01",
              "periodEndDate": 1682553600000,
              "periodEndDateDisplay": "12/31/25",
              "periodEndDateDisplayISO8601": "2025-12-31",
              "isProratable": true,
              "prorationStatus": "The subscription is either currently on, or has passed the re-bill and can't be prorated.",
              "endDate": "endDate",
              "endDateDisplay": "endDateDisplay",
              "endDateDisplayISO8601": "endDateDisplayISO8601",
              "remainingPeriods": -1,
              "nextChargeDate": 1682640000000,
              "nextChargeDateDisplay": "4/28/23",
              "nextChargeDateDisplayISO8601": "2025-01-08",
              "discountTotals": {
                "productLevelDiscountTotal": 0,
                "productLevelDiscountTotalDisplay": "$0.00",
                "couponLevelDiscountTotal": 0,
                "couponLevelDiscountTotalDisplay": "$0.00"
              },
              "currentPlan": {
                "display": "Basic",
                "product": "basic",
                "billingFrequency": "1 month",
                "price": 200,
                "priceDisplay": "$200.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 200,
                "subtotalDisplay": "$200.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 200,
                "totalDisplay": "$200.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1679961600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-01-01",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 200,
                "subscriptionSubtotalDisplay": "$200.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 200,
                "subscriptionTotalDisplay": "$200.00",
                "subscriptionProratedCredit": 200,
                "subscriptionProratedCreditDisplay": "$200.00"
              },
              "proposedPlan": {
                "display": "Premium",
                "product": "premium",
                "billingFrequency": "1 month",
                "price": 300,
                "priceDisplay": "$300.00",
                "discount": 0,
                "discountDisplay": "$0.00",
                "discounts": [
                  {
                    "discountValue": 20
                  }
                ],
                "quantity": 1,
                "subtotal": 300,
                "subtotalDisplay": "$300.00",
                "tax": 0,
                "taxDisplay": "$0.00",
                "total": 300,
                "totalDisplay": "$300.00",
                "taxPercent": 7.75,
                "taxPercentDisplay": "7.75%",
                "periodStartDate": 1679961600000,
                "periodStartDateDisplay": "12/31/25",
                "periodStartDateDisplayISO8601": "2025-01-01",
                "periodEndDate": 1682553600000,
                "periodEndDateDisplay": "12/31/25",
                "periodEndDateDisplayISO8601": "2025-12-31",
                "proratedItemCharge": 300,
                "proratedItemChargeDisplay": "$300.00",
                "proratedItemCredit": 200,
                "proratedItemCreditDisplay": "$200.00",
                "proratedItemSubtotal": 100,
                "proratedItemSubtotalDisplay": "$100.00",
                "proratedItemTax": 0,
                "proratedItemTaxDisplay": "$0.00",
                "proratedItemTotal": 100,
                "proratedItemTotalDisplay": "$100.00",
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
                "subscriptionSubtotal": 300,
                "subscriptionSubtotalDisplay": "$300.00",
                "subscriptionTax": 0,
                "subscriptionTaxDisplay": "$0.00",
                "subscriptionTotal": 300,
                "subscriptionTotalDisplay": "$300.00",
                "subscriptionProratedCharge": 300,
                "subscriptionProratedChargeDisplay": "$300.00"
              },
              "amountDue": {
                "prorationSubtotal": 100,
                "prorationSubtotalDisplay": "$100.00",
                "prorationTax": 0,
                "prorationTaxDisplay": "$0.00",
                "totalAmountDue": 100,
                "totalAmountDueDisplay": "$100.00",
                "nextChargeDate": 1682640000000,
                "nextChargeDateDisplay": "4/28/23",
                "nextChargeDateDisplayISO8601": "2025-01-08",
                "nextChargeAmount": 300,
                "nextChargeAmountDisplay": "$300.00"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/estimate")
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

        var response = await Client.Subscriptions.EstimateAsync(
            new EstimateSubscriptionsRequest
            {
                Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                Quantity = 3,
                Pricing = new EstimateSubscriptionsRequestPricing
                {
                    Price = new EstimateSubscriptionsRequestPricingPrice { Usd = 700, Eur = 630 },
                },
                Addons = new List<EstimateSubscriptionsRequestAddonsItem>()
                {
                    new EstimateSubscriptionsRequestAddonsItem
                    {
                        Product = "widget-enterprise-gold-addon",
                        Quantity = 5,
                        Pricing = new EstimateSubscriptionsRequestAddonsItemPricing
                        {
                            Price = new EstimateSubscriptionsRequestAddonsItemPricingPrice
                            {
                                Usd = 275,
                            },
                        },
                    },
                    new EstimateSubscriptionsRequestAddonsItem
                    {
                        Product = "widget-enterprise-platinum-addon",
                        Quantity = 5,
                        Pricing = new EstimateSubscriptionsRequestAddonsItemPricing
                        {
                            Discount = new DiscountSubscription
                            {
                                Type = DiscountSubscriptionType.Percent,
                                Percentage = 10,
                            },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

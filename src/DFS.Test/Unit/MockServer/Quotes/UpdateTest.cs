using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Quotes;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "currency": "USD",
              "expirationDateDays": 30,
              "fulfillmentTerm": "ON_PAYMENT",
              "items": [
                {
                  "product": "add-on-subscription"
                }
              ],
              "name": "Name of the quote",
              "recipient": {
                "email": "jane.doe@example.com",
                "first": "Jane",
                "last": "Doe"
              },
              "recipientAddress": {
                "country": "US",
                "postalCode": "12345"
              }
            }
            """;

        const string mockResponse = """
            {
              "id": "AB1CD23EFG45H6IJKLMNOPQ78R9S",
              "buyerGenerated": false,
              "copyNotesToInvoice": false,
              "coupon": "TENOFF",
              "created": "2026-09-09T14:51:34.000Z",
              "createdBy": {
                "company": "Example Company",
                "email": "jane.doe@example.com",
                "first": "Jane",
                "last": "Doe",
                "phone": "5555551234",
                "userId": "abCDEFGHijkLmNOpQr_S"
              },
              "currency": "USD",
              "discount": 40,
              "discountDisplay": "$40.00",
              "discountInPayoutCurrency": 40,
              "discountInPayoutCurrencyDisplay": "$40.00",
              "expires": "2026-10-09T14:51:34.000Z",
              "expirationDateDays": 30,
              "fulfillmentTerm": "ON_PAYMENT",
              "items": [
                {
                  "product": "add-on-subscription",
                  "attributes": {
                    "licenseType": "pro",
                    "seats": "5"
                  },
                  "customPrice": false,
                  "display": "Add-on Subscription",
                  "image": "image",
                  "intervalCount": "intervalCount",
                  "period": "Monthly",
                  "periodDays": "periodDays",
                  "quantity": 2,
                  "renewIntoProducts": [
                    {
                      "renewIntoProductId": "DG4UH337PVYDC33XEP3ZH3JHD",
                      "renewIntoPath": "video-subscription",
                      "renewIntoPrice": 9.99,
                      "renewIntoPeriod": "Weekly",
                      "renewIntoLevel": 1,
                      "renewIntoIntervalCount": "2",
                      "renewIntoUpcomingProduct": "audio-subscription"
                    }
                  ],
                  "taxes": [
                    {
                      "taxValue": 0,
                      "totalTaxable": 360
                    }
                  ],
                  "trialDays": 1,
                  "subscription": true,
                  "unitTrialPrice": 0,
                  "trialPriceWithoutTax": 1.1,
                  "trialExtendedPrice": 1.1,
                  "trialExtendedPriceWithoutTax": 1.1,
                  "trialUnitTax": 1.1,
                  "trialExtendedTax": 1.1,
                  "driver": "driver",
                  "type": "type",
                  "unitCouponDiscount": 0,
                  "unitCouponDiscountDisplay": "$0.00",
                  "unitCouponDiscountInPayoutCurrency": 0,
                  "unitCouponDiscountInPayoutCurrencyDisplay": "$0.00",
                  "unitDiscount": 20,
                  "unitDiscountWithoutTax": 20,
                  "unitDiscountDisplay": "$20.00",
                  "unitDiscountInPayoutCurrency": 20,
                  "unitDiscountInPayoutCurrencyDisplay": "$20.00",
                  "unitListPrice": 200,
                  "unitListPriceDisplay": "$200.00",
                  "unitListPriceInPayoutCurrency": 200,
                  "unitListPriceInPayoutCurrencyDisplay": "$200.00",
                  "unitPrice": 180,
                  "unitPriceDisplay": "$180.00",
                  "unitPriceInPayoutCurrency": 180,
                  "unitPriceInPayoutCurrencyDisplay": "$180.00",
                  "unitPriceWithoutTax": 180,
                  "unitPriceWithoutTaxDisplay": "$180.00",
                  "unitListPriceWithoutTax": 200,
                  "unitListPriceWithoutTaxDisplay": "$200.00",
                  "grossModeOption": "grossModeOption",
                  "taxMode": "NET",
                  "priceDetail": {
                    "path": "add-on-subscription",
                    "quantity": 2,
                    "plans": [
                      {
                        "path": "add-on-subscription",
                        "interval": "month",
                        "intervalLength": 1,
                        "prices": [
                          {
                            "path": "add-on-subscription",
                            "showUnitListPrice": 200,
                            "showUnitNetPrice": 180,
                            "showExtendedNetPrice": 360,
                            "showExtendedListPrice": 400,
                            "showUnitDiscountAmount": 20,
                            "showExtendedDiscountAmount": 40,
                            "showExtendedTaxes": 0,
                            "showTaxPercent": 0,
                            "subscriptionUnitListPrice": 200,
                            "subscriptionExtendedNetPrice": 360,
                            "subscriptionUnitDiscountAmount": 20,
                            "subscriptionTaxMode": "NET",
                            "unitListPrice": 200,
                            "unitNetPrice": 180,
                            "unitDiscountAmount": 20,
                            "extendedListPrice": 400,
                            "extendedNetPrice": 360,
                            "extendedDiscountAmount": 40,
                            "withTaxUnitListPrice": 200,
                            "withTaxUnitNetPrice": 180,
                            "withTaxUnitDiscountAmount": 20,
                            "withTaxExtendedListPrice": 400,
                            "withTaxExtendedNetPrice": 360,
                            "withTaxExtendedDiscountAmount": 40,
                            "withoutTaxUnitListPrice": 200,
                            "withoutTaxUnitNetPrice": 180,
                            "withoutTaxUnitDiscountAmount": 20,
                            "withoutTaxExtendedListPrice": 400,
                            "withoutTaxExtendedNetPrice": 360,
                            "withoutTaxExtendedDiscountAmount": 40,
                            "discountPercent": 10,
                            "withTaxUnitProductDiscount": 20,
                            "withTaxExtendedProductDiscount": 40,
                            "withoutTaxUnitProductDiscount": 20,
                            "withoutTaxExtendedProductDiscount": 40,
                            "productDiscountPercent": 0,
                            "roundedWithoutTaxUnitNetPrice": 180,
                            "roundedWithoutTaxExtendedNetPrice": 360,
                            "roundedExtendedTaxes": 0,
                            "roundedWithTaxExtendedNetPrice": 360,
                            "unitTaxes": 0,
                            "extendedTaxes": 0,
                            "taxPercent": 0,
                            "sourceListPrice": 200,
                            "sourceCurrency": "USD",
                            "lineNumber": "LNNS3BGRMB65JEK1FF3N9W9FEEKC",
                            "withholdingAmount": 0,
                            "withholdingAmountUSD": 0,
                            "rules": [
                              {
                                "name": "DetermineCurrencyCode",
                                "reason": "Input currency",
                                "outputCurrency": "USD",
                                "trial": "false",
                                "endPrice": "$200.00 USD",
                                "priceModel": "PER_UNIT",
                                "description": "Load price",
                                "operation": "+ 0.0000",
                                "taxMode": "NET",
                                "taxRate": "0.0000",
                                "taxExempt": "false",
                                "unitPrice": "180.0000",
                                "quantity": "2"
                              }
                            ],
                            "effectiveTaxMode": "NET",
                            "dateLimitsEnabled": false,
                            "discountTiers": [
                              {
                                "min": 1,
                                "withTaxUnitNetPrice": 180,
                                "withoutTaxUnitNetPrice": 180,
                                "withoutTaxUnitDiscountAmount": 20,
                                "withTaxUnitDiscountAmount": 20,
                                "discountPercent": 10,
                                "type": "VOLUME_PERCENT_OFF"
                              }
                            ],
                            "discounts": [
                              {
                                "discountType": "VOLUME_PERCENT_OFF",
                                "discountDuration": 5,
                                "discountPath": "add-on-subscription",
                                "discountUnitAmount": 20,
                                "discountPercent": 10
                              }
                            ],
                            "withTaxStoreCurrencyExtendedNetPrice": 360,
                            "withTaxUSDExtendedNetPrice": 360,
                            "taxCode": "DV021010",
                            "taxFormat": "DIGITAL_ONLY",
                            "pricingPlanRenew": "auto",
                            "customPrice": false,
                            "paidTrial": false,
                            "paymentRequired": true,
                            "reactivationEnabled": false,
                            "reactivationExpirationDays": 0,
                            "taxExemptedUnitAmount": 0,
                            "taxExemptedExtendedAmount": 0,
                            "withoutTaxExemptionUnitNetPrice": 180,
                            "withoutTaxExemptionUnitListPrice": 200,
                            "quantity": 2,
                            "discountPath": "add-on-subscription"
                          }
                        ]
                      }
                    ]
                  },
                  "quantityBehavior": "allow",
                  "quantityDefault": 1,
                  "discountDuration": 5,
                  "cancellationChoice": "AFTER_LAST_NOTIFICATION",
                  "startNewTerm": false,
                  "subscriptionCancelDisabled": false,
                  "notifications": [
                    {
                      "notificationType": "TRIAL_CONVERSION_REMINDER",
                      "enabled": false,
                      "intervals": [
                        {
                          "intervalUnit": "day",
                          "intervalLength": 3
                        }
                      ],
                      "firstIntervalUnit": "day",
                      "firstIntervalLength": 3
                    }
                  ],
                  "productDescriptions": {
                    "display": {
                      "en": "Add-on Subscription"
                    },
                    "summary": {
                      "en": "This is my product summary"
                    }
                  }
                }
              ],
              "name": "Name of the quote",
              "notes": "notes",
              "netTermsDays": 30,
              "quoteUrl": "https://test.onfastspring.com/popup-defaultB2B/account/order/quote/AB1CD23EFG45H6IJKLMNOPQ78R9S",
              "recipient": {
                "company": "Example Company",
                "email": "jane.doe@example.com",
                "first": "Jane",
                "last": "Doe",
                "phone": "5555551234",
                "userId": "userId"
              },
              "recipientAddress": {
                "addressLine1": "123 Main Street",
                "addressLine2": "addressLine2",
                "city": "Example City",
                "country": "US",
                "postalCode": "12345",
                "region": "California"
              },
              "siteId": "aB0CdEFGHIjK",
              "status": "OPEN",
              "statusHistory": [
                {
                  "statusUpdatedTo": "EXPIRED",
                  "statusUpdatedByFullName": "SYSTEM SYSTEM",
                  "statusUpdatedByEmail": "SYSTEM",
                  "statusUpdatedOn": "2026-10-10T00:04:24.000Z"
                }
              ],
              "subtotal": 400,
              "subtotalDisplay": "$400.00",
              "subtotalInPayoutCurrency": 400,
              "subtotalInPayoutCurrencyDisplay": "$400.00",
              "tags": [
                {
                  "key": "tag-key",
                  "value": "Tag Value"
                }
              ],
              "tax": 0,
              "taxRate": 0,
              "taxType": "TAX",
              "total": 360,
              "totalDisplay": "$360.00",
              "totalInPayoutCurrency": 360,
              "totalInPayoutCurrencyDisplay": "$360.00",
              "updated": "2026-10-10T00:04:24.000Z",
              "taxId": "BE09999999XX",
              "source": "MANAGER",
              "sourceIP": "198.51.100.45",
              "orderReference": "AB1234567-8910-11121",
              "isGrossTax": false,
              "invoiceId": "AB12CDE35FGHIJKLMN6OPQRSTUV"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/quotes/AB1CD23EFG45H6IJKLMNOPQ78R9S")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPut()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Quotes.UpdateAsync(
            new UpdateQuoteRequest
            {
                QuoteId = "AB1CD23EFG45H6IJKLMNOPQ78R9S",
                Currency = "USD",
                ExpirationDateDays = 30,
                FulfillmentTerm = UpdateQuoteRequestFulfillmentTerm.OnPayment,
                Items = new List<UpdateQuoteRequestItemsItem>()
                {
                    new UpdateQuoteRequestItemsItem { Product = "add-on-subscription" },
                },
                Name = "Name of the quote",
                Recipient = new UpdateQuoteRequestRecipient
                {
                    Email = "jane.doe@example.com",
                    First = "Jane",
                    Last = "Doe",
                },
                RecipientAddress = new UpdateQuoteRequestRecipientAddress
                {
                    Country = "US",
                    PostalCode = "12345",
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

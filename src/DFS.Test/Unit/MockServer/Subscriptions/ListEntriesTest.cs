using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListEntriesTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            [
              {
                "id": "QT3ktTTKT1-QIAZ8QAjxFQ",
                "beginEntryDate": "2025-01-15",
                "beginPeriodDate": "2025-01-01",
                "endPeriodDate": "2025-11-11",
                "order": {
                  "order": "3KpFRioVTwepRifGJ-iqSg",
                  "id": "3KpFRioVTwepRifGJ-iqSg",
                  "reference": "NKO250115-3434-73110B",
                  "buyerReference": "buyerReference",
                  "ipAddress": "47.198.84.243",
                  "completed": true,
                  "changed": 1734563331876,
                  "changedValue": 1734563331876,
                  "changedInSeconds": 1734563331,
                  "changedDisplay": "12/18/24",
                  "changedDisplayISO8601": "2025-12-31",
                  "changedDisplayEmailEnhancements": "Dec 31, 2025",
                  "changedDisplayEmailEnhancementsWithTime": "Dec 31, 2025 11:08:51 PM",
                  "language": "en",
                  "live": false,
                  "currency": "USD",
                  "payoutCurrency": "USD",
                  "quote": "quote",
                  "invoiceUrl": "https://example.test.onfastspring.com/popup-new-ui/account/order/ORDER123456/invoice/INVOICE123ABC456XYZ789",
                  "siteId": "aBCDE12fGH",
                  "account": "abCdE1FGH2Hij3KLMnOpqR",
                  "total": 799.99,
                  "totalDisplay": "$799.99",
                  "totalInPayoutCurrency": 799.99,
                  "totalInPayoutCurrencyDisplay": "$799.99",
                  "tax": 0,
                  "taxDisplay": "$0.00",
                  "taxInPayoutCurrency": 0,
                  "taxInPayoutCurrencyDisplay": "$0.00",
                  "subtotal": 799.99,
                  "subtotalDisplay": "$799.99",
                  "subtotalInPayoutCurrency": 799.99,
                  "subtotalInPayoutCurrencyDisplay": "$799.99",
                  "discount": 0,
                  "discountDisplay": "$0.00",
                  "discountInPayoutCurrency": 0,
                  "discountInPayoutCurrencyDisplay": "$0.00",
                  "discountWithTax": 0,
                  "discountWithTaxDisplay": "$0.00",
                  "discountWithTaxInPayoutCurrency": 0,
                  "discountWithTaxInPayoutCurrencyDisplay": "$0.00",
                  "billDescriptor": "FS* fsprg.com",
                  "payment": {
                    "type": "test",
                    "cardEnding": "4242"
                  },
                  "customer": {
                    "first": "John",
                    "last": "Doe",
                    "email": "dummy.email@example.com",
                    "phone": "1234567890",
                    "subscribed": false
                  },
                  "address": {
                    "city": "Santa Barbara",
                    "regionCode": "CA",
                    "regionDisplay": "California",
                    "region": "California",
                    "postalCode": "93101",
                    "country": "US",
                    "display": "Santa Barbara, California, 93101, US"
                  },
                  "recipients": [
                    {
                      "recipient": {
                        "first": "John",
                        "last": "Doe",
                        "email": "recipient.email@example.com",
                        "phone": "1234567",
                        "subscribed": false,
                        "account": "dummy-account-id",
                        "address": {
                          "city": "Santa Barbara",
                          "regionCode": "CA",
                          "regionDisplay": "California",
                          "region": "California",
                          "postalCode": "93101",
                          "country": "US",
                          "display": "Santa Barbara, California, 93101, US"
                        }
                      }
                    }
                  ],
                  "notes": [
                    "notes"
                  ],
                  "items": [
                    {
                      "product": "premium-tablet",
                      "quantity": 1,
                      "display": "Premium Tablet",
                      "sku": "sku-67890",
                      "shortDisplay": "Tablet",
                      "subtotal": 799.99,
                      "subtotalDisplay": "$799.99",
                      "subtotalInPayoutCurrency": 799.99,
                      "subtotalInPayoutCurrencyDisplay": "$799.99",
                      "attributes": {
                        "color": "Black",
                        "storage": "128GB"
                      },
                      "discount": 0,
                      "discountDisplay": "$0.00",
                      "discountInPayoutCurrency": 0,
                      "discountInPayoutCurrencyDisplay": "$0.00",
                      "isSubscription": true,
                      "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                      "fulfillments": {
                        "instructions": "<p>Expected delivery within 5 business days.</p>"
                      },
                      "withholdings": {
                        "taxWithholdings": false
                      },
                      "proratedItemChangeAmount": 0,
                      "proratedItemChangeAmountDisplay": "$0.00",
                      "proratedItemChangeAmountInPayoutCurrency": 0,
                      "proratedItemChangeAmountInPayoutCurrencyDisplay": "$0.00",
                      "proratedItemProratedCharge": 0,
                      "proratedItemProratedChargeDisplay": "$0.00",
                      "proratedItemProratedChargeInPayoutCurrency": 0,
                      "proratedItemProratedChargeInPayoutCurrencyDisplay": "$0.00",
                      "proratedItemCreditAmount": 0,
                      "proratedItemCreditAmountDisplay": "$0.00",
                      "proratedItemCreditAmountInPayoutCurrency": 0,
                      "proratedItemCreditAmountInPayoutCurrencyDisplay": "$0.00",
                      "proratedItemTaxAmount": 0,
                      "proratedItemTaxAmountDisplay": "$0.00",
                      "proratedItemTaxAmountInPayoutCurrency": 0,
                      "proratedItemTaxAmountInPayoutCurrencyDisplay": "$0.00",
                      "proratedItemTotal": 0,
                      "proratedItemTotalDisplay": "$0.00",
                      "proratedItemTotalInPayoutCurrency": 0,
                      "proratedItemTotalInPayoutCurrencyDisplay": "$0.00"
                    }
                  ],
                  "returns": [
                    {
                      "return": "AbC1D2eFGH34ijklmnopQrs",
                      "amount": 799.99,
                      "amountDisplay": "$799.99",
                      "amountInPayoutCurrency": 799.99,
                      "amountInPayoutCurrencyDisplay": "$799.99"
                    }
                  ]
                }
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/1abc2DE_FGhIjKLm3NoPQR/entries")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.ListEntriesAsync(
            new ListEntriesSubscriptionsRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

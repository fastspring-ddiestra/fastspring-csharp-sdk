using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "id": "1abc2DE_FGhIjKLm3NoPQR",
              "subscription": "1abc2DE_FGhIjKLm3NoPQR",
              "active": true,
              "state": "trial",
              "isSubscriptionEligibleForPauseByBuyer": false,
              "isPauseScheduled": true,
              "changed": 1573257599032,
              "changedValue": 1573257599032,
              "changedInSeconds": 1573257599,
              "changedDisplay": "11/8/19",
              "live": false,
              "declineReason": "Invalid Card number",
              "paymentMethod": "CREDIT_CARD",
              "expiry": "12/25",
              "cardEnding": "1234",
              "cardType": "VISA",
              "currency": "USD",
              "account": "N8FjcSWcQNeYCc-suM1O8g",
              "product": "example-monthly-subscription",
              "sku": "skusub1",
              "display": "Example Monthly Subscription",
              "quantity": 1,
              "adhoc": false,
              "autoRenew": true,
              "price": 14.95,
              "priceDisplay": "$14.95",
              "priceInPayoutCurrency": 14.95,
              "priceInPayoutCurrencyDisplay": "$14.95",
              "discount": 3.74,
              "discountDisplay": "$3.74",
              "discountInPayoutCurrency": 3.74,
              "discountInPayoutCurrencyDisplay": "$3.74",
              "subtotal": 16.21,
              "subtotalDisplay": "$16.21",
              "subtotalInPayoutCurrency": 16.21,
              "subtotalInPayoutCurrencyDisplay": "$16.21",
              "attributes": {
                "Furious": "Falcon",
                "CustomAttribute2": "CustomValue2"
              },
              "addons": [
                {
                  "product": "example-product-3",
                  "sku": "skuex3",
                  "display": "Example Product 3",
                  "quantity": 1,
                  "price": 5,
                  "priceDisplay": "$5.00"
                }
              ],
              "nextChargeDate": 1764547200000
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/1abc2DE_FGhIjKLm3NoPQR")
                    .WithParam("accountId", "abCdE1FGH2Hij3KLMnOpqR")
                    .WithParam("begin", "2025-01-01")
                    .WithParam("end", "2025-12-31")
                    .WithParam("products", "product-12345")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.RetrieveAsync(
            new RetrieveSubscriptionsRequest
            {
                SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR",
                AccountId = "abCdE1FGH2Hij3KLMnOpqR",
                Begin = new DateOnly(2025, 1, 1),
                End = new DateOnly(2025, 12, 31),
                Products = "product-12345",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

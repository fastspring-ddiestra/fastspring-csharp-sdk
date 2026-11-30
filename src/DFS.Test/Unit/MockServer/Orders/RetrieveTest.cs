using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Orders;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "order": "abcDEFgHiJklM1N-3OP9q",
              "id": "abcDEFgHiJklM1N-3OP9q",
              "reference": "ABC1234567-8910-11121D",
              "buyerReference": "buyerReference",
              "ipAddress": "12.100.123.124",
              "completed": true,
              "changed": 1723838225894,
              "changedValue": 1723838225894,
              "changedInSeconds": 1723838225,
              "changedDisplay": "8/16/24",
              "changedDisplayISO8601": "2024-08-16",
              "changedDisplayEmailEnhancements": "Aug 16, 2024",
              "changedDisplayEmailEnhancementsWithTime": "Aug 16, 2024 07:57:05 PM",
              "language": "en",
              "live": false,
              "currency": "USD",
              "payoutCurrency": "USD",
              "quote": "quote",
              "invoiceUrl": "https://yourexamplestore.onfastspring.com/account/order/YES191015-1265-35113/invoice",
              "paymentMethodType": "paymentMethodType",
              "changedDate": "2024-01-15T09:30:00.000Z",
              "changedDateDisplay": "changedDateDisplay",
              "changedDateValue": 1000000,
              "lastFourDigits": "lastFourDigits",
              "paymentMethodEmail": "paymentMethodEmail",
              "discountTotalDisplay": "discountTotalDisplay",
              "siteId": "LDN5SX4KBZCI2",
              "account": "abcDEFgHiJklM1N-3OP9q",
              "total": 10,
              "totalDisplay": "$10.00",
              "totalInPayoutCurrency": 10,
              "totalInPayoutCurrencyDisplay": "$10.00",
              "tax": 0,
              "taxDisplay": "$0.00",
              "taxInPayoutCurrency": 0,
              "taxInPayoutCurrencyDisplay": "$0.00",
              "subtotal": 10,
              "subtotalDisplay": "$10.00",
              "subtotalInPayoutCurrency": 10,
              "subtotalInPayoutCurrencyDisplay": "$10.00",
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
                "creditcard": "visa",
                "cardEnding": "wire",
                "bank": "4242"
              },
              "customer": {
                "first": "Jane",
                "last": "Doe",
                "email": "first.last@domain.com",
                "phone": "555-555-5555",
                "subscribed": true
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
                    "first": "First",
                    "last": "Last",
                    "email": "first.last@domain.com",
                    "company": "Company Name",
                    "phone": "555-555-5555",
                    "subscribed": true,
                    "account": "abcDEFgHiJklM1N-3OP9q",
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
                {
                  "note": "This is my note.",
                  "creator": "jane.doe@example.com"
                }
              ],
              "items": [
                {
                  "product": "furious-falcon",
                  "quantity": 1,
                  "display": "Furious Falcon",
                  "sku": "sku",
                  "imageUrl": "https://image.com/furious-falcon-logo.png",
                  "shortDisplay": "Furious Falcon",
                  "subtotal": 10,
                  "subtotalDisplay": "$10.00",
                  "subtotalInPayoutCurrency": 10,
                  "subtotalInPayoutCurrencyDisplay": "$10.00",
                  "discount": 0,
                  "discountDisplay": "$0.00",
                  "discountInPayoutCurrency": 0,
                  "discountInPayoutCurrencyDisplay": "$0.00",
                  "isAddon": true,
                  "fulfillments": {
                    "key": "value"
                  },
                  "driver": {
                    "type": "cross-sell",
                    "path": "example-monthly-subscription"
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
              "action": "order.get",
              "result": "success"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/orders/abcDEFgHiJklM1N-3OP9q")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Orders.RetrieveAsync(
            new RetrieveOrdersRequest { OrderId = "abcDEFgHiJklM1N-3OP9q" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

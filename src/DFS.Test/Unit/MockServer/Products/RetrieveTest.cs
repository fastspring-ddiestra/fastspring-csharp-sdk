using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Products;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "products": [
                {
                  "product": "premium-laptop",
                  "parent": "parent",
                  "productAppReference": "abcDEFgHiJklM1N-3OP9q",
                  "display": {
                    "en": "FastSpring Falcon"
                  },
                  "description": {
                    "summary": {
                      "en": "The original FastSpring Falcon"
                    },
                    "action": {
                      "en": "Order now and experience cutting-edge technology."
                    },
                    "full": {
                      "en": "The Premium Laptop comes with an Intel Core i9 processor, 16GB of RAM, and a 1TB SSD. It's designed for power users who demand speed and efficiency in a sleek, portable package."
                    }
                  },
                  "image": "https://image.com/furious-falcon-logo.png",
                  "sku": "sku-12345",
                  "badge": "badge",
                  "rank": 1,
                  "attributes": {
                    "key": "value"
                  },
                  "visibility": "private",
                  "quotable": true,
                  "offers": [
                    {
                      "display": {
                        "en": "Discover our complementary products to maximize your results."
                      },
                      "items": [
                        "wireless-mouse"
                      ]
                    }
                  ],
                  "fulfillments": {
                    "sub-auto-addon_file_0": {
                      "fulfillment": "sub-auto-addon_file_0",
                      "name": "File Download (signed.pdf)",
                      "display": "sub-auto-addon_file.pdf"
                    }
                  },
                  "format": "digital",
                  "taxcode": "DC020500",
                  "taxcodeDescription": "Computer software - prewritten - electronically downloaded",
                  "pricing": {
                    "trial": 2,
                    "intervalLength": 3,
                    "intervalCount": 5,
                    "quantityDefault": 1,
                    "price": {
                      "USD": 10
                    },
                    "quantityDiscounts": {
                      "30": 25
                    },
                    "dateLimitsEnabled": false,
                    "setupFee": {
                      "price": {
                        "USD": 100
                      },
                      "title": {
                        "en": "One-time Setup Fee Title"
                      }
                    },
                    "reminderNotification": {
                      "enabled": true,
                      "intervalLength": 1
                    },
                    "overdueNotification": {
                      "enabled": true,
                      "intervalLength": 1,
                      "amount": 3
                    },
                    "cancellation": {
                      "intervalLength": 1
                    }
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products/premium-laptop")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Products.RetrieveAsync(
            new RetrieveProductsRequest { ProductPath = "premium-laptop" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

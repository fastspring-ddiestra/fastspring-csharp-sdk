using DFS.Products;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Products.Price;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "page": 1,
              "limit": 50,
              "products": [
                {
                  "action": "product.price.get",
                  "result": "success",
                  "product": "basic-laptop",
                  "pricing": {
                    "US": {
                      "currency": "USD",
                      "price": 600,
                      "display": "$600.00",
                      "discountReason": {
                        "en": "Seasonal Promotion"
                      },
                      "discountPeriodCount": 3,
                      "available": {
                        "start": "2025-01-01",
                        "end": "2025-12-31"
                      },
                      "setupFeePrice": 100,
                      "setupFeePriceDisplay": "$100.00",
                      "setupFeeReason": {
                        "en": "One-time Setup Fee"
                      }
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
                    .WithPath("/products/price/basic-laptop")
                    .WithParam("country", "US")
                    .WithParam("currency", "USD")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Products.Price.RetrieveAsync(
            new RetrievePriceRequest
            {
                ProductPath = "basic-laptop",
                Country = "US",
                Currency = "USD",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

using DFS.Products;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Products.Offers;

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
                  "action": "products.offers.get",
                  "result": "success",
                  "product": "basic-laptop",
                  "offers": [
                    {
                      "type": "cross-sell",
                      "display": {
                        "en": "Discover our complementary products to maximize your results."
                      },
                      "items": [
                        "wireless-mouse",
                        "keyboard-cover"
                      ]
                    },
                    {
                      "type": "addon",
                      "display": {
                        "en": "Enhance your experience with additional features."
                      },
                      "items": [
                        "extra-storage"
                      ]
                    },
                    {
                      "type": "upsell",
                      "display": {
                        "en": "Upgrade to the premium version for more features."
                      },
                      "items": [
                        "premium-laptop"
                      ]
                    },
                    {
                      "type": "downsell",
                      "display": {
                        "en": "Switch to a more affordable version of the product."
                      },
                      "items": [
                        "basic-laptop"
                      ]
                    }
                  ]
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products/offers/basic-laptop")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Products.Offers.RetrieveAsync(
            new RetrieveOffersRequest { ProductPath = "basic-laptop" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

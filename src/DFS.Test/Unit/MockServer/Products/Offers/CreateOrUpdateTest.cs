using DFS.Products;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Products.Offers;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateOrUpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "products": [
                {
                  "product": "premium-keyboard",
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

        const string mockResponse = """
            {
              "product": "premium-keyboard",
              "action": "products.offers.create",
              "result": "success"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products/offers/premium-laptop")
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

        var response = await Client.Products.Offers.CreateOrUpdateAsync(
            new CreateorupdateProductOffersRequest
            {
                ProductPath = "premium-laptop",
                Products = new List<CreateorupdateProductOffersRequestProductsItem>()
                {
                    new CreateorupdateProductOffersRequestProductsItem
                    {
                        Product = "premium-keyboard",
                        Offers =
                            new List<CreateorupdateProductOffersRequestProductsItemOffersItem>()
                            {
                                new CreateorupdateProductOffersRequestProductsItemOffersItem
                                {
                                    Type =
                                        CreateorupdateProductOffersRequestProductsItemOffersItemType.CrossSell,
                                    Display =
                                        new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                                        {
                                            En =
                                                "Discover our complementary products to maximize your results.",
                                        },
                                    Items = new List<string>()
                                    {
                                        "wireless-mouse",
                                        "keyboard-cover",
                                    },
                                },
                                new CreateorupdateProductOffersRequestProductsItemOffersItem
                                {
                                    Type =
                                        CreateorupdateProductOffersRequestProductsItemOffersItemType.Addon,
                                    Display =
                                        new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                                        {
                                            En =
                                                "Enhance your experience with additional features.",
                                        },
                                    Items = new List<string>() { "extra-storage" },
                                },
                                new CreateorupdateProductOffersRequestProductsItemOffersItem
                                {
                                    Type =
                                        CreateorupdateProductOffersRequestProductsItemOffersItemType.Upsell,
                                    Display =
                                        new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                                        {
                                            En =
                                                "Upgrade to the premium version for more features.",
                                        },
                                    Items = new List<string>() { "premium-laptop" },
                                },
                                new CreateorupdateProductOffersRequestProductsItemOffersItem
                                {
                                    Type =
                                        CreateorupdateProductOffersRequestProductsItemOffersItemType.Downsell,
                                    Display =
                                        new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                                        {
                                            En =
                                                "Switch to a more affordable version of the product.",
                                        },
                                    Items = new List<string>() { "basic-laptop" },
                                },
                            },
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
              "products": [
                {
                  "product": "premium-keyboard",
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

        const string mockResponse = """
            {
              "product": "premium-keyboard",
              "action": "products.offers.update",
              "result": "success"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products/offers/premium-laptop")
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

        var response = await Client.Products.Offers.CreateOrUpdateAsync(
            new CreateorupdateProductOffersRequest
            {
                ProductPath = "premium-laptop",
                Products = new List<CreateorupdateProductOffersRequestProductsItem>()
                {
                    new CreateorupdateProductOffersRequestProductsItem
                    {
                        Product = "premium-keyboard",
                        Offers =
                            new List<CreateorupdateProductOffersRequestProductsItemOffersItem>()
                            {
                                new CreateorupdateProductOffersRequestProductsItemOffersItem
                                {
                                    Type =
                                        CreateorupdateProductOffersRequestProductsItemOffersItemType.CrossSell,
                                    Display =
                                        new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                                        {
                                            En =
                                                "Discover our complementary products to maximize your results.",
                                        },
                                    Items = new List<string>()
                                    {
                                        "wireless-mouse",
                                        "keyboard-cover",
                                    },
                                },
                                new CreateorupdateProductOffersRequestProductsItemOffersItem
                                {
                                    Type =
                                        CreateorupdateProductOffersRequestProductsItemOffersItemType.Addon,
                                    Display =
                                        new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                                        {
                                            En =
                                                "Enhance your experience with additional features.",
                                        },
                                    Items = new List<string>() { "extra-storage" },
                                },
                                new CreateorupdateProductOffersRequestProductsItemOffersItem
                                {
                                    Type =
                                        CreateorupdateProductOffersRequestProductsItemOffersItemType.Upsell,
                                    Display =
                                        new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                                        {
                                            En =
                                                "Upgrade to the premium version for more features.",
                                        },
                                    Items = new List<string>() { "premium-laptop" },
                                },
                                new CreateorupdateProductOffersRequestProductsItemOffersItem
                                {
                                    Type =
                                        CreateorupdateProductOffersRequestProductsItemOffersItemType.Downsell,
                                    Display =
                                        new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                                        {
                                            En =
                                                "Switch to a more affordable version of the product.",
                                        },
                                    Items = new List<string>() { "basic-laptop" },
                                },
                            },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

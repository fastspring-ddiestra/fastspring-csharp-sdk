using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Products;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class PreviewTaxTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "groups": [
                {
                  "country": "US",
                  "currency": "USD",
                  "zip": "35006",
                  "items": [
                    {
                      "product": "virtual-coaching",
                      "pricing": {
                        "price": 299
                      }
                    }
                  ]
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "action": "product.tax.lookup",
              "result": "success",
              "page": 1,
              "limit": 1,
              "totalItems": 1,
              "totalPages": 1,
              "priceMode": "GROSS",
              "results": [
                {
                  "country": "US",
                  "currency": "USD",
                  "zip": "35006",
                  "totalGroupItems": 1,
                  "items": [
                    {
                      "productPath": "virtual-coaching",
                      "listPrice": 276.85,
                      "listPriceDisplay": "$276.85",
                      "tax": {
                        "jurisdiction": "US",
                        "taxCode": "DC020500",
                        "taxType": "US_SALES_TAX",
                        "taxRate": 0.08,
                        "taxPercent": 8,
                        "taxPrice": 22.15,
                        "taxPriceDisplay": "$22.15"
                      },
                      "productTotal": {
                        "total": 299,
                        "totalDisplay": "$299.00"
                      },
                      "error": {
                        "message": "The virtual product price is invalid for path: virtual-coaching"
                      }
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
                    .WithPath("/products/tax")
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

        var response = await Client.Products.PreviewTaxAsync(
            new TaxRequest
            {
                Groups = new List<TaxGroup>()
                {
                    new TaxGroup
                    {
                        Country = "US",
                        Currency = "USD",
                        Zip = "35006",
                        Items = new List<TaxGroupItem>()
                        {
                            new TaxGroupItem
                            {
                                Product = "virtual-coaching",
                                Pricing = new TaxGroupItemPricing { Price = 299 },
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
              "groups": [
                {
                  "country": "US",
                  "currency": "USD",
                  "zip": "35006",
                  "items": [
                    {
                      "product": "virtual-coaching",
                      "pricing": {
                        "price": 299
                      }
                    }
                  ]
                },
                {
                  "country": "AT",
                  "currency": "EUR",
                  "items": [
                    {
                      "product": "virtual-coaching",
                      "pricing": {
                        "price": 299
                      }
                    },
                    {
                      "product": "advanced-analytics-pro"
                    }
                  ]
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "action": "product.tax.lookup",
              "result": "success",
              "page": 1,
              "limit": 3,
              "totalItems": 3,
              "totalPages": 1,
              "priceMode": "GROSS",
              "results": [
                {
                  "country": "US",
                  "currency": "USD",
                  "zip": "35006",
                  "totalGroupItems": 1,
                  "items": [
                    {
                      "productPath": "virtual-coaching",
                      "listPrice": 276.85,
                      "listPriceDisplay": "$276.85",
                      "tax": {
                        "jurisdiction": "US",
                        "taxCode": "DC020500",
                        "taxType": "US_SALES_TAX",
                        "taxRate": 0.08,
                        "taxPercent": 8,
                        "taxPrice": 22.15,
                        "taxPriceDisplay": "$22.15"
                      },
                      "productTotal": {
                        "total": 299,
                        "totalDisplay": "$299.00"
                      },
                      "error": {
                        "message": "The virtual product price is invalid for path: virtual-coaching"
                      }
                    }
                  ]
                },
                {
                  "country": "AT",
                  "currency": "EUR",
                  "zip": "35006",
                  "totalGroupItems": 2,
                  "items": [
                    {
                      "productPath": "virtual-coaching",
                      "listPrice": 249.17,
                      "listPriceDisplay": "€ 249,17",
                      "tax": {
                        "jurisdiction": "AT",
                        "taxCode": "DC020500",
                        "taxType": "VAT_TAX",
                        "taxRate": 0.2,
                        "taxPercent": 20,
                        "taxPrice": 49.83,
                        "taxPriceDisplay": "€ 49,83"
                      },
                      "productTotal": {
                        "total": 299,
                        "totalDisplay": "€ 299,00"
                      },
                      "error": {
                        "message": "The virtual product price is invalid for path: virtual-coaching"
                      }
                    },
                    {
                      "productPath": "advanced-analytics-pro",
                      "listPrice": 1095,
                      "listPriceDisplay": "€ 1 095,00",
                      "tax": {
                        "jurisdiction": "AT",
                        "taxCode": "DC020500",
                        "taxType": "VAT_TAX",
                        "taxRate": 0.2,
                        "taxPercent": 20,
                        "taxPrice": 219,
                        "taxPriceDisplay": "€ 219,00"
                      },
                      "productTotal": {
                        "total": 1314,
                        "totalDisplay": "€ 1 314,00"
                      },
                      "error": {
                        "message": "The virtual product price is invalid for path: virtual-coaching"
                      }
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
                    .WithPath("/products/tax")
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

        var response = await Client.Products.PreviewTaxAsync(
            new TaxRequest
            {
                Groups = new List<TaxGroup>()
                {
                    new TaxGroup
                    {
                        Country = "US",
                        Currency = "USD",
                        Zip = "35006",
                        Items = new List<TaxGroupItem>()
                        {
                            new TaxGroupItem
                            {
                                Product = "virtual-coaching",
                                Pricing = new TaxGroupItemPricing { Price = 299 },
                            },
                        },
                    },
                    new TaxGroup
                    {
                        Country = "AT",
                        Currency = "EUR",
                        Items = new List<TaxGroupItem>()
                        {
                            new TaxGroupItem
                            {
                                Product = "virtual-coaching",
                                Pricing = new TaxGroupItemPricing { Price = 299 },
                            },
                            new TaxGroupItem { Product = "advanced-analytics-pro" },
                        },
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
              "groups": [
                {
                  "country": "US",
                  "currency": "USD",
                  "zip": "35006",
                  "items": [
                    {
                      "product": "virtual-coaching"
                    }
                  ]
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "action": "product.tax.lookup",
              "result": "success",
              "page": 1,
              "limit": 1,
              "totalItems": 1,
              "totalPages": 1,
              "priceMode": "GROSS",
              "results": [
                {
                  "country": "US",
                  "currency": "USD",
                  "zip": "35006",
                  "totalGroupItems": 1,
                  "items": [
                    {
                      "productPath": "virtual-coaching",
                      "listPrice": 276.85,
                      "listPriceDisplay": "$276.85",
                      "tax": {
                        "jurisdiction": "US",
                        "taxCode": "DC020500",
                        "taxType": "US_SALES_TAX",
                        "taxRate": 0.08,
                        "taxPercent": 8,
                        "taxPrice": 22.15,
                        "taxPriceDisplay": "$22.15"
                      },
                      "productTotal": {
                        "total": 299,
                        "totalDisplay": "$299.00"
                      },
                      "error": {
                        "message": "The virtual product price is invalid for path: virtual-coaching"
                      }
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
                    .WithPath("/products/tax")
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

        var response = await Client.Products.PreviewTaxAsync(
            new TaxRequest
            {
                Groups = new List<TaxGroup>()
                {
                    new TaxGroup
                    {
                        Country = "US",
                        Currency = "USD",
                        Zip = "35006",
                        Items = new List<TaxGroupItem>()
                        {
                            new TaxGroupItem { Product = "virtual-coaching" },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

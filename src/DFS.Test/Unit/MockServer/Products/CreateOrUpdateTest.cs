using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;
using OneOf;

namespace DFS.Test.Unit.MockServer.Products;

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
                  "product": "new-laptop",
                  "display": {
                    "en": "New Laptop"
                  },
                  "pricing": {
                    "price": {
                      "USD": 444.99,
                      "EUR": 899.99
                    },
                    "trial": 14,
                    "interval": "month",
                    "intervalLength": 1,
                    "quantityBehavior": "allow",
                    "paymentCollected": true,
                    "paidTrial": false,
                    "quantityDiscounts": {
                      "10": 25
                    },
                    "discountReason": {
                      "en": "Seasonal Promotion"
                    },
                    "discountDuration": 1,
                    "reminderNotification": {
                      "enabled": true,
                      "interval": "day",
                      "intervalLength": 3
                    },
                    "overdueNotification": {
                      "enabled": true,
                      "interval": "day",
                      "intervalLength": 3,
                      "amount": 10
                    },
                    "cancellation": {
                      "interval": "month",
                      "intervalLength": 2
                    }
                  },
                  "badge": {
                    "en": "Best Value"
                  },
                  "rank": 1,
                  "description": {
                    "summary": {
                      "en": "A lightweight, high-performance laptop."
                    },
                    "action": {
                      "en": "Buy now to experience unparalleled portability."
                    },
                    "full": {
                      "en": "The New Laptop is designed for students and professionals on the go."
                    }
                  },
                  "fulfillment": {
                    "instructions": {
                      "en": "Ships within 2-3 business days.",
                      "es": "Se envía en 2-3 días hábiles."
                    }
                  },
                  "image": "https://example.com/images/new-laptop.jpg",
                  "format": "digital",
                  "sku": "sku-98765",
                  "attributes": {
                    "color": "Silver",
                    "storage": "512GB SSD"
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "products": [
                {
                  "product": "new-laptop",
                  "action": "product.create",
                  "created.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "updated.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products")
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

        var response = await Client.Products.CreateOrUpdateAsync(
            new CreateoneormorenewproductsRequest
            {
                Products = new List<CreateoneormorenewproductsRequestProductsItem>()
                {
                    new CreateoneormorenewproductsRequestProductsItem
                    {
                        Product = "new-laptop",
                        Display = new CreateoneormorenewproductsRequestProductsItemDisplay
                        {
                            En = "New Laptop",
                        },
                        Pricing = new CreateoneormorenewproductsRequestProductsItemPricing
                        {
                            Price = new CreateoneormorenewproductsRequestProductsItemPricingPrice
                            {
                                Usd = 444.99,
                                Eur = 899.99,
                            },
                            Trial = 14,
                            Interval =
                                CreateoneormorenewproductsRequestProductsItemPricingInterval.Month,
                            IntervalLength = 1,
                            QuantityBehavior =
                                CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior.Allow,
                            PaymentCollected = true,
                            PaidTrial = false,
                            QuantityDiscounts = new Dictionary<
                                string,
                                OneOf<double, Dictionary<string, double>>
                            >()
                            {
                                { "10", 25 },
                            },
                            DiscountReason =
                                new CreateoneormorenewproductsRequestProductsItemPricingDiscountReason
                                {
                                    En = "Seasonal Promotion",
                                },
                            DiscountDuration = 1,
                            ReminderNotification =
                                new CreateoneormorenewproductsRequestProductsItemPricingReminderNotification
                                {
                                    Enabled = true,
                                    Interval =
                                        CreateoneormorenewproductsRequestProductsItemPricingReminderNotificationInterval.Day,
                                    IntervalLength = 3,
                                },
                            OverdueNotification =
                                new CreateoneormorenewproductsRequestProductsItemPricingOverdueNotification
                                {
                                    Enabled = true,
                                    Interval =
                                        CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval.Day,
                                    IntervalLength = 3,
                                    Amount = 10,
                                },
                            Cancellation =
                                new CreateoneormorenewproductsRequestProductsItemPricingCancellation
                                {
                                    Interval =
                                        CreateoneormorenewproductsRequestProductsItemPricingCancellationInterval.Month,
                                    IntervalLength = 2,
                                },
                        },
                        Badge = new CreateoneormorenewproductsRequestProductsItemBadge
                        {
                            En = "Best Value",
                        },
                        Rank = 1,
                        Description = new CreateoneormorenewproductsRequestProductsItemDescription
                        {
                            Summary =
                                new CreateoneormorenewproductsRequestProductsItemDescriptionSummary
                                {
                                    En = "A lightweight, high-performance laptop.",
                                },
                            Action =
                                new CreateoneormorenewproductsRequestProductsItemDescriptionAction
                                {
                                    En = "Buy now to experience unparalleled portability.",
                                },
                            Full = new CreateoneormorenewproductsRequestProductsItemDescriptionFull
                            {
                                En =
                                    "The New Laptop is designed for students and professionals on the go.",
                            },
                        },
                        Fulfillment = new CreateoneormorenewproductsRequestProductsItemFulfillment
                        {
                            Instructions =
                                new CreateoneormorenewproductsRequestProductsItemFulfillmentInstructions
                                {
                                    En = "Ships within 2-3 business days.",
                                    Es = "Se envía en 2-3 días hábiles.",
                                },
                        },
                        Image = "https://example.com/images/new-laptop.jpg",
                        Format = CreateoneormorenewproductsRequestProductsItemFormat.Digital,
                        Sku = "sku-98765",
                        Attributes = new CreateoneormorenewproductsRequestProductsItemAttributes
                        {
                            Color = "Silver",
                            Storage = "512GB SSD",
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
                  "product": "existing-laptop",
                  "display": {
                    "en": "Updated Laptop Name"
                  },
                  "pricing": {
                    "price": {
                      "USD": 899.99,
                      "EUR": 799.99
                    }
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "products": [
                {
                  "product": "new-laptop",
                  "action": "product.create",
                  "created.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "updated.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products")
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

        var response = await Client.Products.CreateOrUpdateAsync(
            new CreateoneormorenewproductsRequest
            {
                Products = new List<CreateoneormorenewproductsRequestProductsItem>()
                {
                    new CreateoneormorenewproductsRequestProductsItem
                    {
                        Product = "existing-laptop",
                        Display = new CreateoneormorenewproductsRequestProductsItemDisplay
                        {
                            En = "Updated Laptop Name",
                        },
                        Pricing = new CreateoneormorenewproductsRequestProductsItemPricing
                        {
                            Price = new CreateoneormorenewproductsRequestProductsItemPricingPrice
                            {
                                Usd = 899.99,
                                Eur = 799.99,
                            },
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
              "products": [
                {
                  "product": "trial-plan-premium",
                  "display": {
                    "en": "Premium Plan Trial - No Payment Required"
                  },
                  "pricing": {
                    "price": {
                      "USD": 19.99,
                      "EUR": 17.99
                    },
                    "trial": 30,
                    "interval": "month",
                    "intervalLength": 1,
                    "quantityDefault": 1,
                    "paymentCollected": false,
                    "paidTrial": false,
                    "trialPrice": {
                      "USD": 0,
                      "EUR": 0
                    }
                  },
                  "description": {
                    "summary": {
                      "en": "Start your free trial of the Premium Plan today. No payment method needed."
                    }
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "products": [
                {
                  "product": "new-laptop",
                  "action": "product.create",
                  "created.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "updated.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products")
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

        var response = await Client.Products.CreateOrUpdateAsync(
            new CreateoneormorenewproductsRequest
            {
                Products = new List<CreateoneormorenewproductsRequestProductsItem>()
                {
                    new CreateoneormorenewproductsRequestProductsItem
                    {
                        Product = "trial-plan-premium",
                        Display = new CreateoneormorenewproductsRequestProductsItemDisplay
                        {
                            En = "Premium Plan Trial - No Payment Required",
                        },
                        Pricing = new CreateoneormorenewproductsRequestProductsItemPricing
                        {
                            Price = new CreateoneormorenewproductsRequestProductsItemPricingPrice
                            {
                                Usd = 19.99,
                                Eur = 17.99,
                            },
                            Trial = 30,
                            Interval =
                                CreateoneormorenewproductsRequestProductsItemPricingInterval.Month,
                            IntervalLength = 1,
                            QuantityDefault = 1,
                            PaymentCollected = false,
                            PaidTrial = false,
                            TrialPrice =
                                new CreateoneormorenewproductsRequestProductsItemPricingTrialPrice
                                {
                                    Usd = 0,
                                    Eur = 0,
                                },
                        },
                        Description = new CreateoneormorenewproductsRequestProductsItemDescription
                        {
                            Summary =
                                new CreateoneormorenewproductsRequestProductsItemDescriptionSummary
                                {
                                    En =
                                        "Start your free trial of the Premium Plan today. No payment method needed.",
                                },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_4()
    {
        const string requestJson = """
            {
              "products": [
                {
                  "product": "basic",
                  "display": {
                    "en": "Basic Plan"
                  },
                  "pricing": {
                    "price": {
                      "USD": 9.99
                    }
                  },
                  "badge": {
                    "en": "Basic"
                  },
                  "rank": 2
                },
                {
                  "product": "premium",
                  "display": {
                    "en": "Premium Plan"
                  },
                  "pricing": {
                    "price": {
                      "USD": 19.99
                    }
                  },
                  "badge": {
                    "en": "Best Value"
                  },
                  "rank": 1
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "products": [
                {
                  "product": "new-laptop",
                  "action": "product.create",
                  "created.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "updated.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products")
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

        var response = await Client.Products.CreateOrUpdateAsync(
            new CreateoneormorenewproductsRequest
            {
                Products = new List<CreateoneormorenewproductsRequestProductsItem>()
                {
                    new CreateoneormorenewproductsRequestProductsItem
                    {
                        Product = "basic",
                        Display = new CreateoneormorenewproductsRequestProductsItemDisplay
                        {
                            En = "Basic Plan",
                        },
                        Pricing = new CreateoneormorenewproductsRequestProductsItemPricing
                        {
                            Price = new CreateoneormorenewproductsRequestProductsItemPricingPrice
                            {
                                Usd = 9.99,
                            },
                        },
                        Badge = new CreateoneormorenewproductsRequestProductsItemBadge
                        {
                            En = "Basic",
                        },
                        Rank = 2,
                    },
                    new CreateoneormorenewproductsRequestProductsItem
                    {
                        Product = "premium",
                        Display = new CreateoneormorenewproductsRequestProductsItemDisplay
                        {
                            En = "Premium Plan",
                        },
                        Pricing = new CreateoneormorenewproductsRequestProductsItemPricing
                        {
                            Price = new CreateoneormorenewproductsRequestProductsItemPricingPrice
                            {
                                Usd = 19.99,
                            },
                        },
                        Badge = new CreateoneormorenewproductsRequestProductsItemBadge
                        {
                            En = "Best Value",
                        },
                        Rank = 1,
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
              "products": [
                {
                  "product": "new-laptop",
                  "display": {
                    "en": "New Laptop"
                  },
                  "pricing": {
                    "price": {
                      "USD": 444.99,
                      "EUR": 899.99
                    },
                    "trial": 14,
                    "interval": "month",
                    "intervalLength": 1,
                    "quantityBehavior": "allow",
                    "paymentCollected": true,
                    "paidTrial": false,
                    "quantityDiscounts": {
                      "10": 25
                    },
                    "discountReason": {
                      "en": "Seasonal Promotion"
                    },
                    "discountDuration": 1,
                    "reminderNotification": {
                      "enabled": true,
                      "interval": "day",
                      "intervalLength": 3
                    },
                    "overdueNotification": {
                      "enabled": true,
                      "interval": "day",
                      "intervalLength": 3,
                      "amount": 10
                    },
                    "cancellation": {
                      "interval": "month",
                      "intervalLength": 2
                    }
                  },
                  "badge": {
                    "en": "Best Value"
                  },
                  "rank": 1,
                  "description": {
                    "summary": {
                      "en": "A lightweight, high-performance laptop."
                    },
                    "action": {
                      "en": "Buy now to experience unparalleled portability."
                    },
                    "full": {
                      "en": "The New Laptop is designed for students and professionals on the go."
                    }
                  },
                  "fulfillment": {
                    "instructions": {
                      "en": "Ships within 2-3 business days.",
                      "es": "Se envía en 2-3 días hábiles."
                    }
                  },
                  "image": "https://example.com/images/new-laptop.jpg",
                  "format": "digital",
                  "sku": "sku-98765",
                  "attributes": {
                    "color": "Silver",
                    "storage": "512GB SSD"
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "products": [
                {
                  "product": "new-laptop",
                  "action": "product.create",
                  "created.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "updated.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products")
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

        var response = await Client.Products.CreateOrUpdateAsync(
            new CreateoneormorenewproductsRequest
            {
                Products = new List<CreateoneormorenewproductsRequestProductsItem>()
                {
                    new CreateoneormorenewproductsRequestProductsItem
                    {
                        Product = "new-laptop",
                        Display = new CreateoneormorenewproductsRequestProductsItemDisplay
                        {
                            En = "New Laptop",
                        },
                        Pricing = new CreateoneormorenewproductsRequestProductsItemPricing
                        {
                            Price = new CreateoneormorenewproductsRequestProductsItemPricingPrice
                            {
                                Usd = 444.99,
                                Eur = 899.99,
                            },
                            Trial = 14,
                            Interval =
                                CreateoneormorenewproductsRequestProductsItemPricingInterval.Month,
                            IntervalLength = 1,
                            QuantityBehavior =
                                CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior.Allow,
                            PaymentCollected = true,
                            PaidTrial = false,
                            QuantityDiscounts = new Dictionary<
                                string,
                                OneOf<double, Dictionary<string, double>>
                            >()
                            {
                                { "10", 25 },
                            },
                            DiscountReason =
                                new CreateoneormorenewproductsRequestProductsItemPricingDiscountReason
                                {
                                    En = "Seasonal Promotion",
                                },
                            DiscountDuration = 1,
                            ReminderNotification =
                                new CreateoneormorenewproductsRequestProductsItemPricingReminderNotification
                                {
                                    Enabled = true,
                                    Interval =
                                        CreateoneormorenewproductsRequestProductsItemPricingReminderNotificationInterval.Day,
                                    IntervalLength = 3,
                                },
                            OverdueNotification =
                                new CreateoneormorenewproductsRequestProductsItemPricingOverdueNotification
                                {
                                    Enabled = true,
                                    Interval =
                                        CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval.Day,
                                    IntervalLength = 3,
                                    Amount = 10,
                                },
                            Cancellation =
                                new CreateoneormorenewproductsRequestProductsItemPricingCancellation
                                {
                                    Interval =
                                        CreateoneormorenewproductsRequestProductsItemPricingCancellationInterval.Month,
                                    IntervalLength = 2,
                                },
                        },
                        Badge = new CreateoneormorenewproductsRequestProductsItemBadge
                        {
                            En = "Best Value",
                        },
                        Rank = 1,
                        Description = new CreateoneormorenewproductsRequestProductsItemDescription
                        {
                            Summary =
                                new CreateoneormorenewproductsRequestProductsItemDescriptionSummary
                                {
                                    En = "A lightweight, high-performance laptop.",
                                },
                            Action =
                                new CreateoneormorenewproductsRequestProductsItemDescriptionAction
                                {
                                    En = "Buy now to experience unparalleled portability.",
                                },
                            Full = new CreateoneormorenewproductsRequestProductsItemDescriptionFull
                            {
                                En =
                                    "The New Laptop is designed for students and professionals on the go.",
                            },
                        },
                        Fulfillment = new CreateoneormorenewproductsRequestProductsItemFulfillment
                        {
                            Instructions =
                                new CreateoneormorenewproductsRequestProductsItemFulfillmentInstructions
                                {
                                    En = "Ships within 2-3 business days.",
                                    Es = "Se envía en 2-3 días hábiles.",
                                },
                        },
                        Image = "https://example.com/images/new-laptop.jpg",
                        Format = CreateoneormorenewproductsRequestProductsItemFormat.Digital,
                        Sku = "sku-98765",
                        Attributes = new CreateoneormorenewproductsRequestProductsItemAttributes
                        {
                            Color = "Silver",
                            Storage = "512GB SSD",
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_6()
    {
        const string requestJson = """
            {
              "products": [
                {
                  "product": "new-laptop",
                  "display": {
                    "en": "New Laptop"
                  },
                  "pricing": {
                    "price": {
                      "USD": 444.99,
                      "EUR": 899.99
                    },
                    "trial": 14,
                    "interval": "month",
                    "intervalLength": 1,
                    "quantityBehavior": "allow",
                    "paymentCollected": true,
                    "paidTrial": false,
                    "quantityDiscounts": {
                      "10": 25
                    },
                    "discountReason": {
                      "en": "Seasonal Promotion"
                    },
                    "discountDuration": 1,
                    "reminderNotification": {
                      "enabled": true,
                      "interval": "day",
                      "intervalLength": 3
                    },
                    "overdueNotification": {
                      "enabled": true,
                      "interval": "day",
                      "intervalLength": 3,
                      "amount": 10
                    },
                    "cancellation": {
                      "interval": "month",
                      "intervalLength": 2
                    }
                  },
                  "badge": {
                    "en": "Best Value"
                  },
                  "rank": 1,
                  "description": {
                    "summary": {
                      "en": "A lightweight, high-performance laptop."
                    },
                    "action": {
                      "en": "Buy now to experience unparalleled portability."
                    },
                    "full": {
                      "en": "The New Laptop is designed for students and professionals on the go."
                    }
                  },
                  "fulfillment": {
                    "instructions": {
                      "en": "Ships within 2-3 business days.",
                      "es": "Se envía en 2-3 días hábiles."
                    }
                  },
                  "image": "https://example.com/images/new-laptop.jpg",
                  "format": "digital",
                  "sku": "sku-98765",
                  "attributes": {
                    "color": "Silver",
                    "storage": "512GB SSD"
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "products": [
                {
                  "product": "existing-laptop",
                  "action": "product.update",
                  "created.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "updated.id": "kyCJS3ovQ4qhfjA-PPzv_g",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/products")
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

        var response = await Client.Products.CreateOrUpdateAsync(
            new CreateoneormorenewproductsRequest
            {
                Products = new List<CreateoneormorenewproductsRequestProductsItem>()
                {
                    new CreateoneormorenewproductsRequestProductsItem
                    {
                        Product = "new-laptop",
                        Display = new CreateoneormorenewproductsRequestProductsItemDisplay
                        {
                            En = "New Laptop",
                        },
                        Pricing = new CreateoneormorenewproductsRequestProductsItemPricing
                        {
                            Price = new CreateoneormorenewproductsRequestProductsItemPricingPrice
                            {
                                Usd = 444.99,
                                Eur = 899.99,
                            },
                            Trial = 14,
                            Interval =
                                CreateoneormorenewproductsRequestProductsItemPricingInterval.Month,
                            IntervalLength = 1,
                            QuantityBehavior =
                                CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior.Allow,
                            PaymentCollected = true,
                            PaidTrial = false,
                            QuantityDiscounts = new Dictionary<
                                string,
                                OneOf<double, Dictionary<string, double>>
                            >()
                            {
                                { "10", 25 },
                            },
                            DiscountReason =
                                new CreateoneormorenewproductsRequestProductsItemPricingDiscountReason
                                {
                                    En = "Seasonal Promotion",
                                },
                            DiscountDuration = 1,
                            ReminderNotification =
                                new CreateoneormorenewproductsRequestProductsItemPricingReminderNotification
                                {
                                    Enabled = true,
                                    Interval =
                                        CreateoneormorenewproductsRequestProductsItemPricingReminderNotificationInterval.Day,
                                    IntervalLength = 3,
                                },
                            OverdueNotification =
                                new CreateoneormorenewproductsRequestProductsItemPricingOverdueNotification
                                {
                                    Enabled = true,
                                    Interval =
                                        CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval.Day,
                                    IntervalLength = 3,
                                    Amount = 10,
                                },
                            Cancellation =
                                new CreateoneormorenewproductsRequestProductsItemPricingCancellation
                                {
                                    Interval =
                                        CreateoneormorenewproductsRequestProductsItemPricingCancellationInterval.Month,
                                    IntervalLength = 2,
                                },
                        },
                        Badge = new CreateoneormorenewproductsRequestProductsItemBadge
                        {
                            En = "Best Value",
                        },
                        Rank = 1,
                        Description = new CreateoneormorenewproductsRequestProductsItemDescription
                        {
                            Summary =
                                new CreateoneormorenewproductsRequestProductsItemDescriptionSummary
                                {
                                    En = "A lightweight, high-performance laptop.",
                                },
                            Action =
                                new CreateoneormorenewproductsRequestProductsItemDescriptionAction
                                {
                                    En = "Buy now to experience unparalleled portability.",
                                },
                            Full = new CreateoneormorenewproductsRequestProductsItemDescriptionFull
                            {
                                En =
                                    "The New Laptop is designed for students and professionals on the go.",
                            },
                        },
                        Fulfillment = new CreateoneormorenewproductsRequestProductsItemFulfillment
                        {
                            Instructions =
                                new CreateoneormorenewproductsRequestProductsItemFulfillmentInstructions
                                {
                                    En = "Ships within 2-3 business days.",
                                    Es = "Se envía en 2-3 días hábiles.",
                                },
                        },
                        Image = "https://example.com/images/new-laptop.jpg",
                        Format = CreateoneormorenewproductsRequestProductsItemFormat.Digital,
                        Sku = "sku-98765",
                        Attributes = new CreateoneormorenewproductsRequestProductsItemAttributes
                        {
                            Color = "Silver",
                            Storage = "512GB SSD",
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

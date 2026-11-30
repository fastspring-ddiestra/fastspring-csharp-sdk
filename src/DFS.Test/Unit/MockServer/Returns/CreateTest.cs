using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Returns;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "returns": [
                {
                  "order": "abCdE1FGH2Hij3KLMnOpqR",
                  "reason": "DUPLICATE_ORDER",
                  "note": "As requested by customer",
                  "notification": "ORIGINAL",
                  "refundType": "FULL"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "returns": [
                {
                  "return": "aBCDE12fGH3iJkL4mNOpqr",
                  "quote": "quote",
                  "reference": "ABC1234567-8910-11121D",
                  "completed": true,
                  "changed": 1731381500223,
                  "changedValue": 1731381500223,
                  "changedInSeconds": 1731381500,
                  "changedDisplay": "11/12/24",
                  "changedDisplayISO8601": "2024-11-12",
                  "live": false,
                  "account": "abCdE1FGH2Hij3KLMnOpqR",
                  "currency": "USD",
                  "payoutCurrency": "USD",
                  "totalReturn": 5,
                  "totalReturnDisplay": "$5.00",
                  "totalReturnInPayoutCurrency": 5,
                  "totalReturnInPayoutCurrencyDisplay": "$5.00",
                  "tax": 0,
                  "taxDisplay": "$0.00",
                  "taxInPayoutCurrency": 0,
                  "taxInPayoutCurrencyDisplay": "$0.00",
                  "subtotal": 5,
                  "subtotalDisplay": "$5.00",
                  "subtotalInPayoutCurrency": 5,
                  "subtotalInPayoutCurrencyDisplay": "$5.00",
                  "totalRefundInPayoutCurrency": 5,
                  "payment": {
                    "type": "test",
                    "cardEnding": "4242"
                  },
                  "reason": "Duplicate Order",
                  "note": "As requested by customer",
                  "type": "RETURN",
                  "refundPerformerType": "api",
                  "refundSourceComponent": "refund",
                  "original": {
                    "id": "AbC1D2eFGH34ijklmnopQrs",
                    "order": "AbC1D2eFGH34ijklmnopQrs",
                    "reference": "ABC123456-7891-01112",
                    "account": "abCdE1FGH2Hij3KLMnOpqR",
                    "currency": "USD",
                    "payoutCurrency": "USD",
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
                    "notes": [
                      "notes"
                    ],
                    "tags": {
                      "TagKey1": "test123",
                      "TagKey2": "TagValue2"
                    }
                  },
                  "customer": {
                    "first": "Jane",
                    "last": "Doe",
                    "email": "jane.doe@example.com",
                    "company": "Example Company",
                    "phone": "5555551234",
                    "subscribed": true
                  },
                  "items": [
                    {
                      "product": "furious-falcon",
                      "quantity": 0,
                      "display": "Furious Falcon",
                      "sku": "sku-12345",
                      "refundType": "Partial Refund",
                      "subtotal": 5,
                      "subtotalDisplay": "$5.00",
                      "subtotalInPayoutCurrency": 5,
                      "subtotalInPayoutCurrencyDisplay": "$5.00",
                      "attributes": {
                        "AttributeKey1": "AttributeValue1",
                        "AttributeKey2": "AttributeValue2"
                      },
                      "withholdings": {
                        "taxWithholdings": false
                      }
                    }
                  ],
                  "refundPerformer": "jane.doe@example.com",
                  "action": "return.create",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/returns")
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

        var response = await Client.Returns.CreateAsync(
            new PostReturnsRequest
            {
                Returns = new List<PostReturnsRequestReturnsItem>()
                {
                    new PostReturnsRequestReturnsItem
                    {
                        Order = "abCdE1FGH2Hij3KLMnOpqR",
                        Reason = PostReturnsRequestReturnsItemReason.DuplicateOrder,
                        Note = "As requested by customer",
                        Notification = PostReturnsRequestReturnsItemNotification.Original,
                        RefundType = PostReturnsRequestReturnsItemRefundType.Full,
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
              "returns": [
                {
                  "order": "abCdE1FGH2Hij3KLMnOpqR",
                  "reason": "DUPLICATE_ORDER",
                  "note": "As requested by customer",
                  "notification": "ORIGINAL",
                  "refundType": "PARTIAL",
                  "items": [
                    {
                      "product": "your-product-path-ID-1",
                      "amount": 15.75
                    }
                  ]
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "returns": [
                {
                  "return": "aBCDE12fGH3iJkL4mNOpqr",
                  "quote": "quote",
                  "reference": "ABC1234567-8910-11121D",
                  "completed": true,
                  "changed": 1731381500223,
                  "changedValue": 1731381500223,
                  "changedInSeconds": 1731381500,
                  "changedDisplay": "11/12/24",
                  "changedDisplayISO8601": "2024-11-12",
                  "live": false,
                  "account": "abCdE1FGH2Hij3KLMnOpqR",
                  "currency": "USD",
                  "payoutCurrency": "USD",
                  "totalReturn": 5,
                  "totalReturnDisplay": "$5.00",
                  "totalReturnInPayoutCurrency": 5,
                  "totalReturnInPayoutCurrencyDisplay": "$5.00",
                  "tax": 0,
                  "taxDisplay": "$0.00",
                  "taxInPayoutCurrency": 0,
                  "taxInPayoutCurrencyDisplay": "$0.00",
                  "subtotal": 5,
                  "subtotalDisplay": "$5.00",
                  "subtotalInPayoutCurrency": 5,
                  "subtotalInPayoutCurrencyDisplay": "$5.00",
                  "totalRefundInPayoutCurrency": 5,
                  "payment": {
                    "type": "test",
                    "cardEnding": "4242"
                  },
                  "reason": "Duplicate Order",
                  "note": "As requested by customer",
                  "type": "RETURN",
                  "refundPerformerType": "api",
                  "refundSourceComponent": "refund",
                  "original": {
                    "id": "AbC1D2eFGH34ijklmnopQrs",
                    "order": "AbC1D2eFGH34ijklmnopQrs",
                    "reference": "ABC123456-7891-01112",
                    "account": "abCdE1FGH2Hij3KLMnOpqR",
                    "currency": "USD",
                    "payoutCurrency": "USD",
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
                    "notes": [
                      "notes"
                    ],
                    "tags": {
                      "TagKey1": "test123",
                      "TagKey2": "TagValue2"
                    }
                  },
                  "customer": {
                    "first": "Jane",
                    "last": "Doe",
                    "email": "jane.doe@example.com",
                    "company": "Example Company",
                    "phone": "5555551234",
                    "subscribed": true
                  },
                  "items": [
                    {
                      "product": "furious-falcon",
                      "quantity": 0,
                      "display": "Furious Falcon",
                      "sku": "sku-12345",
                      "refundType": "Partial Refund",
                      "subtotal": 5,
                      "subtotalDisplay": "$5.00",
                      "subtotalInPayoutCurrency": 5,
                      "subtotalInPayoutCurrencyDisplay": "$5.00",
                      "attributes": {
                        "AttributeKey1": "AttributeValue1",
                        "AttributeKey2": "AttributeValue2"
                      },
                      "withholdings": {
                        "taxWithholdings": false
                      }
                    }
                  ],
                  "refundPerformer": "jane.doe@example.com",
                  "action": "return.create",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/returns")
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

        var response = await Client.Returns.CreateAsync(
            new PostReturnsRequest
            {
                Returns = new List<PostReturnsRequestReturnsItem>()
                {
                    new PostReturnsRequestReturnsItem
                    {
                        Order = "abCdE1FGH2Hij3KLMnOpqR",
                        Reason = PostReturnsRequestReturnsItemReason.DuplicateOrder,
                        Note = "As requested by customer",
                        Notification = PostReturnsRequestReturnsItemNotification.Original,
                        RefundType = PostReturnsRequestReturnsItemRefundType.Partial,
                        Items = new List<PostReturnsRequestReturnsItemItemsItem>()
                        {
                            new PostReturnsRequestReturnsItemItemsItem
                            {
                                Product = "your-product-path-ID-1",
                                Amount = 15.75,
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
              "returns": [
                {
                  "order": "1-abCdE1FGH2Hij3KLMnOp",
                  "reason": "DUPLICATE_ORDER",
                  "note": "As requested by customer",
                  "notification": "ORIGINAL",
                  "refundType": "FULL"
                },
                {
                  "order": "2-abCdE1FGH2Hij3KLMnOp",
                  "reason": "DUPLICATE_ORDER",
                  "note": "As requested by customer",
                  "notification": "ORIGINAL",
                  "refundType": "PARTIAL",
                  "items": [
                    {
                      "product": "your-product-path-ID-1",
                      "amount": 15.75
                    }
                  ]
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "returns": [
                {
                  "return": "aBCDE12fGH3iJkL4mNOpqr",
                  "quote": "quote",
                  "reference": "ABC1234567-8910-11121D",
                  "completed": true,
                  "changed": 1731381500223,
                  "changedValue": 1731381500223,
                  "changedInSeconds": 1731381500,
                  "changedDisplay": "11/12/24",
                  "changedDisplayISO8601": "2024-11-12",
                  "live": false,
                  "account": "abCdE1FGH2Hij3KLMnOpqR",
                  "currency": "USD",
                  "payoutCurrency": "USD",
                  "totalReturn": 5,
                  "totalReturnDisplay": "$5.00",
                  "totalReturnInPayoutCurrency": 5,
                  "totalReturnInPayoutCurrencyDisplay": "$5.00",
                  "tax": 0,
                  "taxDisplay": "$0.00",
                  "taxInPayoutCurrency": 0,
                  "taxInPayoutCurrencyDisplay": "$0.00",
                  "subtotal": 5,
                  "subtotalDisplay": "$5.00",
                  "subtotalInPayoutCurrency": 5,
                  "subtotalInPayoutCurrencyDisplay": "$5.00",
                  "totalRefundInPayoutCurrency": 5,
                  "payment": {
                    "type": "test",
                    "cardEnding": "4242"
                  },
                  "reason": "Duplicate Order",
                  "note": "As requested by customer",
                  "type": "RETURN",
                  "refundPerformerType": "api",
                  "refundSourceComponent": "refund",
                  "original": {
                    "id": "AbC1D2eFGH34ijklmnopQrs",
                    "order": "AbC1D2eFGH34ijklmnopQrs",
                    "reference": "ABC123456-7891-01112",
                    "account": "abCdE1FGH2Hij3KLMnOpqR",
                    "currency": "USD",
                    "payoutCurrency": "USD",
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
                    "notes": [
                      "notes"
                    ],
                    "tags": {
                      "TagKey1": "test123",
                      "TagKey2": "TagValue2"
                    }
                  },
                  "customer": {
                    "first": "Jane",
                    "last": "Doe",
                    "email": "jane.doe@example.com",
                    "company": "Example Company",
                    "phone": "5555551234",
                    "subscribed": true
                  },
                  "items": [
                    {
                      "product": "furious-falcon",
                      "quantity": 0,
                      "display": "Furious Falcon",
                      "sku": "sku-12345",
                      "refundType": "Partial Refund",
                      "subtotal": 5,
                      "subtotalDisplay": "$5.00",
                      "subtotalInPayoutCurrency": 5,
                      "subtotalInPayoutCurrencyDisplay": "$5.00",
                      "attributes": {
                        "AttributeKey1": "AttributeValue1",
                        "AttributeKey2": "AttributeValue2"
                      },
                      "withholdings": {
                        "taxWithholdings": false
                      }
                    }
                  ],
                  "refundPerformer": "jane.doe@example.com",
                  "action": "return.create",
                  "result": "success"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/returns")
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

        var response = await Client.Returns.CreateAsync(
            new PostReturnsRequest
            {
                Returns = new List<PostReturnsRequestReturnsItem>()
                {
                    new PostReturnsRequestReturnsItem
                    {
                        Order = "1-abCdE1FGH2Hij3KLMnOp",
                        Reason = PostReturnsRequestReturnsItemReason.DuplicateOrder,
                        Note = "As requested by customer",
                        Notification = PostReturnsRequestReturnsItemNotification.Original,
                        RefundType = PostReturnsRequestReturnsItemRefundType.Full,
                    },
                    new PostReturnsRequestReturnsItem
                    {
                        Order = "2-abCdE1FGH2Hij3KLMnOp",
                        Reason = PostReturnsRequestReturnsItemReason.DuplicateOrder,
                        Note = "As requested by customer",
                        Notification = PostReturnsRequestReturnsItemNotification.Original,
                        RefundType = PostReturnsRequestReturnsItemRefundType.Partial,
                        Items = new List<PostReturnsRequestReturnsItemItemsItem>()
                        {
                            new PostReturnsRequestReturnsItemItemsItem
                            {
                                Product = "your-product-path-ID-1",
                                Amount = 15.75,
                            },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

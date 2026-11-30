using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class TransferTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "initiatedBy": "first.last@domain.com",
              "sourceAccountId": "aAB0cdefGHiJkL0m8n8OpQ",
              "targetAccount": {
                "email": "first.last@domain.com",
                "account": {
                  "firstName": "First",
                  "lastName": "Last",
                  "company": "Company Name",
                  "phone": "555-555-5555",
                  "language": "en",
                  "address": {
                    "line1": "123 Main Street",
                    "city": "Santa Barbara",
                    "region": "US-CA",
                    "country": "US",
                    "postalCode": "93101"
                  }
                }
              },
              "subscriptions": [
                "1abc2DE_FGhIjKLm3NoPQR",
                "12cDfgHIjKLmNOPqRs_tUV"
              ]
            }
            """;

        const string mockResponse = """
            {
              "status": "200",
              "siteId": "aBCDE12fGH",
              "sourceAccountId": "abCdE1FGH2Hij3KLMnOpqR",
              "targetAccountId": "rST2uv1wXy279zABCd_E2f",
              "transferredSubscriptions": [
                "1abc2DE_FGhIjKLm3NoPQR"
              ],
              "failedSubscriptions": [
                {
                  "subscriptionId": "12cDfgHIjKLmNOPqRs_tUV",
                  "errorMessage": "Subscription not found",
                  "errorCode": "SUBSCRIPTION_NOT_FOUND"
                }
              ],
              "remainingSubscriptions": [
                "a12cD2-eFGhIjKLXn4OPqR"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/transfer")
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

        var response = await Client.Subscriptions.TransferAsync(
            new TransferSubscriptionsRequest
            {
                InitiatedBy = "first.last@domain.com",
                SourceAccountId = "aAB0cdefGHiJkL0m8n8OpQ",
                TargetAccount = new TransferSubscriptionsRequestTargetAccount
                {
                    Email = "first.last@domain.com",
                    Account = new TransferSubscriptionsRequestTargetAccountAccount
                    {
                        FirstName = "First",
                        LastName = "Last",
                        Company = "Company Name",
                        Phone = "555-555-5555",
                        Language = "en",
                        Address = new TransferSubscriptionsRequestTargetAccountAccountAddress
                        {
                            Line1 = "123 Main Street",
                            City = "Santa Barbara",
                            Region = "US-CA",
                            Country = "US",
                            PostalCode = "93101",
                        },
                    },
                },
                Subscriptions = new List<string>()
                {
                    "1abc2DE_FGhIjKLm3NoPQR",
                    "12cDfgHIjKLmNOPqRs_tUV",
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
              "initiatedBy": "first.last@domain.com",
              "sourceAccountId": "aAB0cdefGHiJkL0m8n8OpQ",
              "targetAccount": {
                "email": "first.last@domain.com",
                "account": {
                  "address": {}
                }
              },
              "subscriptions": [
                "1abc2DE_FGhIjKLm3NoPQR",
                "12cDfgHIjKLmNOPqRs_tUV"
              ]
            }
            """;

        const string mockResponse = """
            {
              "status": "200",
              "siteId": "aBCDE12fGH",
              "sourceAccountId": "abCdE1FGH2Hij3KLMnOpqR",
              "targetAccountId": "rST2uv1wXy279zABCd_E2f",
              "transferredSubscriptions": [
                "1abc2DE_FGhIjKLm3NoPQR"
              ],
              "failedSubscriptions": [
                {
                  "subscriptionId": "12cDfgHIjKLmNOPqRs_tUV",
                  "errorMessage": "Subscription not found",
                  "errorCode": "SUBSCRIPTION_NOT_FOUND"
                }
              ],
              "remainingSubscriptions": [
                "a12cD2-eFGhIjKLXn4OPqR"
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/transfer")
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

        var response = await Client.Subscriptions.TransferAsync(
            new TransferSubscriptionsRequest
            {
                InitiatedBy = "first.last@domain.com",
                SourceAccountId = "aAB0cdefGHiJkL0m8n8OpQ",
                TargetAccount = new TransferSubscriptionsRequestTargetAccount
                {
                    Email = "first.last@domain.com",
                    Account = new TransferSubscriptionsRequestTargetAccountAccount
                    {
                        Address = new TransferSubscriptionsRequestTargetAccountAccountAddress(),
                    },
                },
                Subscriptions = new List<string>()
                {
                    "1abc2DE_FGhIjKLm3NoPQR",
                    "12cDfgHIjKLmNOPqRs_tUV",
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

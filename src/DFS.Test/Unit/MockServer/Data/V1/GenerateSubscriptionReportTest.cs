using DFS.Data;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Data.V1;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GenerateSubscriptionReportTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "filter": {
                "startDate": "2026-10-01",
                "endDate": "2026-10-31"
              },
              "reportColumns": [
                "product_path",
                "subscribers",
                "mrr"
              ],
              "groupBy": [
                "product_path"
              ],
              "pageCount": 10,
              "pageNumber": 1
            }
            """;

        const string mockResponse = """
            {
              "totalRows": 1,
              "report": [
                {
                  "arr": 1080,
                  "subscriptions": 1,
                  "subscriber_loss": 0,
                  "customer_churn": 0,
                  "subscribers": 1,
                  "mrr_growth_rate": 0,
                  "new_subscribers": 0,
                  "average_mrr": 90,
                  "mrr": 90,
                  "product_name": "primary subscription (addon-subscription)",
                  "occurred_date": "2025-01-01",
                  "cancellations": 0,
                  "revenue_churn": 0,
                  "lifetime_value": 0,
                  "mrr_decrease": 0,
                  "mrr_increase": 0,
                  "site_id": "AbC1De2FGhi",
                  "country_name": "Uruguay",
                  "activations": 0
                }
              ],
              "request": {
                "filter": {
                  "startDate": "2025-01-01",
                  "endDate": "2025-12-31",
                  "productNames": [
                    "primary subscription (addon-subscription)"
                  ],
                  "countryNames": [
                    "Uruguay"
                  ]
                },
                "reportColumns": [
                  "arr",
                  "subscriptions",
                  "subscriber_loss",
                  "mrr_add_on",
                  "product_name"
                ],
                "pageCount": 30,
                "pageNumber": 1,
                "async": false,
                "notificationEmails": [
                  "jane.doe@example.com"
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/data/v1/subscription")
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

        var response = await Client.Data.V1.GenerateSubscriptionReportAsync(
            new GenerateSubscriptionReportRequest
            {
                Filter = new GenerateSubscriptionReportRequestFilter
                {
                    StartDate = new DateOnly(2026, 10, 1),
                    EndDate = new DateOnly(2026, 10, 31),
                },
                ReportColumns = new List<string>() { "product_path", "subscribers", "mrr" },
                GroupBy = new List<string>() { "product_path" },
                PageCount = 10,
                PageNumber = 1,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

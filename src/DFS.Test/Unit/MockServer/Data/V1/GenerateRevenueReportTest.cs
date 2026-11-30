using DFS.Data;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Data.V1;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GenerateRevenueReportTest : BaseMockServerTest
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
                "Product_Path",
                "Income_in_USD"
              ],
              "groupBy": [
                "Product_Path"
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
                  "coupon": "10OFF",
                  "company_name": "FastSpring QA",
                  "country_name": "Colombia",
                  "country_iso": "CO",
                  "return_true_false": false
                }
              ],
              "request": {
                "filter": {
                  "startDate": "2025-01-01",
                  "endDate": "2025-12-31",
                  "syncDate": "2024-12-31",
                  "productNames": [
                    "toxin product (toxin-product)"
                  ],
                  "productPaths": [
                    "toxin-product"
                  ],
                  "countryISO": [
                    "CO"
                  ]
                },
                "reportColumns": [
                  "Company_Name",
                  "Country_ISO",
                  "Country_Name",
                  "Coupon"
                ],
                "groupBy": [
                  "Company_Name",
                  "Country_ISO",
                  "Country_Name"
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
                    .WithPath("/data/v1/revenue")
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

        var response = await Client.Data.V1.GenerateRevenueReportAsync(
            new GenerateRevenueReportRequest
            {
                Filter = new GenerateRevenueReportRequestFilter
                {
                    StartDate = new DateOnly(2026, 10, 1),
                    EndDate = new DateOnly(2026, 10, 31),
                },
                ReportColumns = new List<string>() { "Product_Path", "Income_in_USD" },
                GroupBy = new List<string>() { "Product_Path" },
                PageCount = 10,
                PageNumber = 1,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

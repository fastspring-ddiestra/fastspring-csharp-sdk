using DFS.Subscriptions.CancelSurvey;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using global::System.Globalization;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions.CancelSurvey.Response;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class QueryTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "startDate": "2025-01-01T00:00:00.000Z",
              "endDate": "2026-01-31T23:59:59.000Z",
              "pagination": {
                "limit": 30,
                "offset": 0
              }
            }
            """;

        const string mockResponse = """
            {
              "totalRecords": 3,
              "totalPages": 1,
              "surveys": [
                {
                  "id": "2cDfgHIjKLmNOPqRs_tUV",
                  "subscriptionId": "aBCDE12fGH3iJkL4mNOpqr",
                  "reasonId": "7",
                  "name": "other",
                  "displayName": "Other",
                  "lang": "en",
                  "description": "Other",
                  "feedbackText": "We decided to switch to another tool that better meets our integration needs.",
                  "site": "ABC0DE1GHIJ2",
                  "productPath": "fastspring-falcon",
                  "creationTime": "Tue Mar 25 17:27:52 UTC 2025"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/cancelSurvey/response/query")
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

        var response = await Client.Subscriptions.CancelSurvey.Response.QueryAsync(
            new QueryResponseRequest
            {
                StartDate = DateTime.Parse(
                    "2025-01-01T00:00:00.000Z",
                    null,
                    DateTimeStyles.AdjustToUniversal
                ),
                EndDate = DateTime.Parse(
                    "2026-01-31T23:59:59.000Z",
                    null,
                    DateTimeStyles.AdjustToUniversal
                ),
                Pagination = new QueryResponseRequestPagination { Limit = 30, Offset = 0 },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

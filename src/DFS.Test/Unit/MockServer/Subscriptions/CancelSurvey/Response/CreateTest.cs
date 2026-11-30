using DFS.Subscriptions.CancelSurvey;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions.CancelSurvey.Response;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "subscription": "aBCDE12fGH3iJkL4mNOpqr",
              "cancelSurvey": {
                "reasonId": "1"
              }
            }
            """;

        const string mockResponse = """
            {
              "id": "2cDfgHIjKLmNOPqRs_tUV",
              "reasonId": "7",
              "name": "other",
              "displayName": "Other",
              "description": "Other",
              "feedbackText": "Optional feedback text",
              "lang": "en"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/cancelSurvey/response")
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

        var response = await Client.Subscriptions.CancelSurvey.Response.CreateAsync(
            new CreateResponseRequest
            {
                Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                CancelSurvey = new CreateResponseRequestCancelSurvey
                {
                    ReasonId = CreateResponseRequestCancelSurveyReasonId.One,
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

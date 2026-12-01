using DFS.Subscriptions;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions.CancelSurvey;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "language": "en",
              "site": "ABC0DE1GHIJ2",
              "subscription": {
                "subscriptionId": "1abc2DE_FGhIjKLm3NoPQR",
                "product": {
                  "path": "furious-falcon",
                  "displayName": "Furious Falcon"
                }
              },
              "reasons": [
                {
                  "id": "5",
                  "name": "integration",
                  "displayName": "Integration",
                  "enabled": true,
                  "description": "It doesn't work well with my existing tools or systems."
                },
                {
                  "id": "6",
                  "name": "alternative",
                  "displayName": "Alternative",
                  "enabled": true,
                  "description": "I switched to a different product or needed missing features."
                },
                {
                  "id": "7",
                  "name": "other",
                  "displayName": "Other",
                  "enabled": true,
                  "description": "Other"
                }
              ],
              "cancelSurvey": {
                "reasonId": "6",
                "name": "alternative",
                "displayName": "Alternative",
                "description": "I switched to a different product or needed missing features.",
                "feedbackText": "Switching to a competitor with better integration.",
                "lang": "en"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/cancelSurvey/reasons/1abc2DE_FGhIjKLm3NoPQR")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.CancelSurvey.RetrieveAsync(
            new RetrieveCancelSurveyRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "language": "en",
              "site": "ABC0DE1GHIJ2",
              "subscription": {
                "subscriptionId": "1abc2DE_FGhIjKLm3NoPQR",
                "product": {
                  "path": "fastspring-falcon",
                  "displayName": "FastSpring Falcon"
                }
              },
              "reasons": [
                {
                  "id": "1",
                  "name": "cost",
                  "displayName": "Alternative",
                  "enabled": true,
                  "description": "I switched to a different product or needed missing features."
                }
              ],
              "cancelSurvey": {
                "reasonId": "6",
                "name": "alternative",
                "displayName": "Alternative",
                "description": "I switched to a different product or needed missing features.",
                "feedbackText": "Switching to a competitor with better integration.",
                "lang": "en"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/cancelSurvey/reasons/1abc2DE_FGhIjKLm3NoPQR")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Subscriptions.CancelSurvey.RetrieveAsync(
            new RetrieveCancelSurveyRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

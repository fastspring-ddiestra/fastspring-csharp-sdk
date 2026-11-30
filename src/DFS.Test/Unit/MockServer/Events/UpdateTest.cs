using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Events;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "processed": true
            }
            """;

        const string mockResponse = """
            {
              "id": "ABCDEFGHIJK1LMNOPQR2STUV3WXYZAB",
              "processed": true,
              "created": 1729545999690,
              "type": "account.created",
              "live": true,
              "data": {
                "id": "abcDEFgHiJklM1N-3OP9qRST",
                "account": "abcDEFgHiJklM1N-3OP9qRST",
                "contact": {
                  "first": "First",
                  "last": "Last",
                  "email": "first.last@domain.com",
                  "company": "Company Name",
                  "phone": "555-555-5555",
                  "subscribed": true
                },
                "address": {
                  "addressLine1": "123 Main Street",
                  "addressLine2": "Apt. 456",
                  "city": "Santa Barbara",
                  "country": "US",
                  "postalCode": "93101",
                  "region": "US-CA",
                  "regionCustom": "regionCustom",
                  "company": "Company Name"
                },
                "language": "en",
                "country": "US",
                "lookup": {
                  "global": "ab-Cd9e8F6ghiJ-Okl3M3n"
                },
                "url": "https://user.test.onfastspring.com/account"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/events/ABCDEFGHIJK1LMNOPQR2STUV3WXYZAB")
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

        var response = await Client.Events.UpdateAsync(
            new UpdateasingleeventRequest
            {
                EventId = "ABCDEFGHIJK1LMNOPQR2STUV3WXYZAB",
                Processed = true,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

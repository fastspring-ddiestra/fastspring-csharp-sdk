using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Events;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListUnprocessedTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "action": "events.get",
              "result": "success",
              "page": 1,
              "limit": 50,
              "nextPage": 1,
              "total": 1,
              "events": [
                {
                  "id": "ABCDEFGHIJK1LMNOPQR2STUV3WXYZAB",
                  "processed": false,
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
                      "company": "Company Name"
                    },
                    "language": "en",
                    "country": "US",
                    "lookup": {
                      "global": "ab-Cd9e8F6ghiJ-Okl3M3n"
                    },
                    "url": "https://user.test.onfastspring.com/account"
                  },
                  "event": "ABCDEFGHIJK1LMNOPQR2STUV3WXYZAB"
                }
              ],
              "data": [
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
              ],
              "more": false
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/events/unprocessed")
                    .WithParam("begin", "2025-01-01")
                    .WithParam("end", "2025-01-31")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Events.ListUnprocessedAsync(
            new ListUnprocessedEventsRequest
            {
                Begin = new DateOnly(2025, 1, 1),
                End = new DateOnly(2025, 1, 31),
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

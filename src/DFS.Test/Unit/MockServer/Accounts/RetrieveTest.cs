using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Accounts;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "id": "abcDEFgHiJklM1N-3OP9q",
              "account": "abcDEFgHiJklM1N-3OP9q",
              "action": "account.get",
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
                "region": "US-CA",
                "regionCustom": "California",
                "postalCode": "93101",
                "company": "Company Name"
              },
              "language": "en",
              "country": "US",
              "lookup": {
                "global": "ab-Cd9e8F6ghiJ-Okl3M3n",
                "custom": "customKey"
              },
              "url": "https://user.test.onfastspring.com/account",
              "payment": {
                "methods": 1,
                "active": 1
              },
              "orders": [
                "aAB0cdefGHiJkL0m8n8OpQ",
                "rST2uv1wXy279zABCd_E2f"
              ],
              "subscriptions": [
                "84a1bCDEf86g_-HijK_LMN"
              ],
              "charges": [
                {
                  "currency": "USD",
                  "total": 100,
                  "payoutCurrency": "USD",
                  "totalInPayoutCurrency": 100,
                  "status": "successful",
                  "order": "aAB0cdefGHiJkL0m8n8OpQ",
                  "orderReference": "ABC230906-7581-30108",
                  "subscription": "84a1bCDEf86g_-HijK_LMN",
                  "timestamp": 1693959029538,
                  "timestampValue": 1693959029538,
                  "timestampInSeconds": 1693959029,
                  "timestampDisplay": "8/2/24",
                  "timestampDisplayISO8601": "2024-08-02"
                }
              ],
              "subscribed": true,
              "result": "success",
              "taxExemptionData": "US-12345678"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/accounts/abcDEFgHiJklM1N-3OP9q")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Accounts.RetrieveAsync(
            new RetrieveAccountsRequest { AccountId = "abcDEFgHiJklM1N-3OP9q" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

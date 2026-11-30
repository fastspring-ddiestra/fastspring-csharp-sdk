using DFS.Subscriptions;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Subscriptions.ProformaInvoice;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "subscription": "1abc2DE_FGhIjKLm3NoPQR",
              "product": "subscription1monthly",
              "prorate": false,
              "quantity": 2
            }
            """;

        const string mockResponse = """
            {
              "invoice": {
                "id": "proforma12345",
                "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                "product": "subscription1monthly",
                "quantity": 2,
                "total_price": {
                  "USD": 200
                },
                "prorated": false,
                "language": "es",
                "created_at": "2025-01-01T12:34:56.000Z"
              },
              "proformaInvoiceHeader": {
                "currency": "USD",
                "timezone": "UTC",
                "language": "es",
                "message": "Esta factura y el monto en la proxima fecha de pago son validos siempre y cuando no haya cambios en el plan de suscripcion y/o los detalles de facturacion desde la fecha de hoy hasta la proxima fecha de cobro.",
                "logoUrl": "https://example.com/logo.png",
                "proFormaInvoiceCreationDate": 1656016000000,
                "proFormaInvoiceCreationDateDisplay": "02/14/25",
                "proFormaInvoiceCreationDateDisplayISO8601": "2025-02-14",
                "proFormaInvoiceExpirationDate": 1658617600000,
                "proFormaInvoiceExpirationDateDisplay": "02/14/25",
                "proFormaInvoiceExpirationDateDisplayISO8601": "2025-02-14"
              },
              "supportContact": {
                "name": "FastSpring Support",
                "email": "support@fastspring.com",
                "url": "https://www.fastspring.com/support"
              },
              "merchantContact": {
                "merchantName": "FastSpring",
                "merchantAddress": "11 W Victoria St Suite 207A Santa Barbara, CA 93101 US"
              },
              "coTerm": {
                "account": "account123",
                "coTermGroupId": "coTermGroup123"
              },
              "contact": {
                "email": "customer@example.com",
                "firstName": "John",
                "phone": "123-456-7890",
                "company": "Customer Company",
                "address": {
                  "accountId": "account123",
                  "addressLine1": "123 Main St",
                  "city": "Anytown",
                  "region": "CA",
                  "postalCode": "12345",
                  "country": "US"
                }
              },
              "items": {
                "subscription": "aBCDE12fGH3iJkL4mNOpqr",
                "product": "subscription1monthly",
                "quantity": 2,
                "price": {
                  "USD": 200
                }
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/subscriptions/proformaInvoice")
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

        var response = await Client.Subscriptions.ProformaInvoice.CreateAsync(
            new CreateProformaInvoiceRequest
            {
                Subscription = "1abc2DE_FGhIjKLm3NoPQR",
                Product = "subscription1monthly",
                Prorate = false,
                Quantity = 2,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

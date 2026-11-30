using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Invoices;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class RetrieveTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "id": "ABCD0EF1GHIJKLMNOPQRSTUVWXYZ",
              "acquisitionTransactionId": "ABCD0EF1GHIJKLMNOPQRSTUVWXYZ",
              "acquisitionReturnTransactionId": "acquisitionReturnTransactionId",
              "bankPaymentInstruction": "bankPaymentInstruction",
              "companyName": "recipient@example.com",
              "createdOn": "2026-11-17T15:37:882",
              "currency": "USD",
              "customerReference": "customerReference",
              "dueDate": "2026-12-17T00:00:000",
              "eguiNumber": "eguiNumber",
              "items": [
                {
                  "id": "AB0CDE1FGHIJKL2M3N4OPQRS5T6U",
                  "acquisitionTransactionItemId": "aB0Cd1E2FGh3Ij-K4LMNop",
                  "display": "Sample Product Display Name",
                  "invoiceId": "ABCD0EF1GHIJKLMNOPQRSTUVWXYZ",
                  "parentId": "parentId",
                  "childItems": [
                    "childItems"
                  ],
                  "productFormat": "DIGITAL",
                  "productPath": "sample-product",
                  "productType": "BASE",
                  "listPrice": 25,
                  "freeTrialPeriod": "freeTrialPeriod",
                  "period": "period",
                  "periodCount": 1,
                  "periodEndDate": "2024-01-15T09:30:00.000Z",
                  "periodPrice": 1.1,
                  "shippingPrice": 1.1,
                  "totalPreShippingPrice": 100,
                  "itemTaxes": [
                    {
                      "id": "ABCDEF0G1HI2JK3LMN4OPQRSTU5V",
                      "itemId": "AB0CDE1FGHIJKL2M3N4OPQRS5T6U",
                      "value": 6,
                      "taxRate": 6,
                      "taxType": "US_SALES_TAX"
                    }
                  ],
                  "subscription": false,
                  "autoRenew": true,
                  "taxExempt": false,
                  "quantity": 4,
                  "siblingPosition": 1,
                  "extendedItemDescription": "Extended product description with additional details."
                }
              ],
              "status": "CANCELED",
              "language": "en",
              "invoiceOrderType": "invoiceOrderType",
              "invoiceSecret": "TAX01ABCDEFGHIJ2KLMNOP3QRSTUV4WXYZABC5DEFGHIJKLMNOPQ",
              "invoiceType": "CREDIT_MEMO",
              "netTermsDays": 10,
              "orderApprovalType": "orderApprovalType",
              "orderIsResumable": true,
              "orderReference": "ABC012345-6789-01234",
              "paymentDate": "2026-12-31T23:10:30.000Z",
              "paymentReceiverAddress": {
                "id": "ABC0DEFGHIJKL1MNOP23Q4RSTUVW",
                "addressLine1": "123 Main Street",
                "addressLine2": "Suite 100",
                "city": "Metropolis",
                "region": "CA",
                "postalCode": "12345",
                "country": "US",
                "regionCustom": "regionCustom",
                "addressServiceId": "addressServiceId"
              },
              "paymentReceiver": {
                "id": "ABC0DEFGHI1JKL2MN3OPQRS4TUVW",
                "email": "recipient@example.com",
                "firstName": "John",
                "lastName": "Smith",
                "fullName": "John Smith",
                "companyName": "Example Company",
                "phoneNumber": "+1 555 000-0001",
                "website": "https://example.com",
                "contactType": "SHIP-TO",
                "contactServiceId": "contactServiceId",
                "contactOrganizationId": "contactOrganizationId"
              },
              "purchaser": {
                "id": "ABC0DEFGHI1JKL2MN3OPQRS4TUVW",
                "email": "recipient@example.com",
                "firstName": "John",
                "lastName": "Smith",
                "fullName": "John Smith",
                "companyName": "Example Company",
                "phoneNumber": "+1 555 000-0001",
                "website": "https://example.com",
                "contactType": "SHIP-TO",
                "contactServiceId": "contactServiceId",
                "contactOrganizationId": "contactOrganizationId"
              },
              "purchaserAddress": {
                "id": "ABC0DEFGHIJKL1MNOP23Q4RSTUVW",
                "addressLine1": "123 Main Street",
                "addressLine2": "Suite 100",
                "city": "Metropolis",
                "region": "CA",
                "postalCode": "12345",
                "country": "US",
                "regionCustom": "regionCustom",
                "addressServiceId": "addressServiceId"
              },
              "purchaserOrganization": {
                "organizationId": "ORGABCDEFGHIJKLMNOPQRST0U1VWX",
                "organizationName": "Example Company",
                "organizationType": "S Corporation",
                "organizationReference": "REF-001"
              },
              "receiver": {
                "id": "ABC0DEFGHI1JKL2MN3OPQRS4TUVW",
                "email": "recipient@example.com",
                "firstName": "John",
                "lastName": "Smith",
                "fullName": "John Smith",
                "companyName": "Example Company",
                "phoneNumber": "+1 555 000-0001",
                "website": "https://example.com",
                "contactType": "SHIP-TO",
                "contactServiceId": "contactServiceId",
                "contactOrganizationId": "contactOrganizationId"
              },
              "receiverAddress": {
                "id": "ABC0DEFGHIJKL1MNOP23Q4RSTUVW",
                "addressLine1": "123 Main Street",
                "addressLine2": "Suite 100",
                "city": "Metropolis",
                "region": "CA",
                "postalCode": "12345",
                "country": "US",
                "regionCustom": "regionCustom",
                "addressServiceId": "addressServiceId"
              },
              "receiverOrganization": {
                "organizationId": "ORGABCDEFGHIJKLMNOPQRST0U1VWX",
                "organizationName": "Example Company",
                "organizationType": "S Corporation",
                "organizationReference": "REF-001"
              },
              "refunds": [
                "refunds"
              ],
              "reminderDate": "2024-01-15T09:30:00.000Z",
              "shippingTotal": 0,
              "subTotal": 59.8,
              "siteId": "ABC0DE1GHIJ2",
              "siteMainUrl": "siteMainUrl",
              "siteSupportEmail": "siteSupportEmail",
              "taxExemptionId": "taxExemptionId",
              "taxRate": 6,
              "taxType": "US_SALES_TAX",
              "totalOrderValue": 63.39,
              "totalDiscountValue": 0,
              "totalListPriceValue": 1.1,
              "totalTaxValue": 3.59,
              "updatedOn": "2024-01-15T09:30:00.000Z",
              "version": "2",
              "notes": "Add notes here.",
              "tagsJson": "{\"costCenter\": \"CC-1042\", \"purchaseOrder\": \"PO-2026-Q2-0042\"}"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/invoices/ABCD0EF1GHIJKLMNOPQRSTUVWXYZ")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Invoices.RetrieveAsync(
            new RetrieveInvoicesRequest { InvoiceId = "ABCD0EF1GHIJKLMNOPQRSTUVWXYZ" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

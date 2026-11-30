using DFS;
using DFS.Test.Unit.MockServer;
using DFS.Test.Utils;
using global::System.Globalization;
using NUnit.Framework;

namespace DFS.Test.Unit.MockServer.Invoices;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "currencyCode": "USD",
              "languageCode": "en",
              "autoConvertPaymentCurrency": true,
              "contacts": [
                {
                  "contactType": "deliverTo",
                  "contact": {
                    "email": "recipient@example.com",
                    "firstName": "John",
                    "lastName": "Smith",
                    "phoneNumber": "+1 555 000-0001",
                    "companyName": "Example Company",
                    "website": "https://example.com"
                  },
                  "address": {
                    "addressLine1": "123 Main Street",
                    "addressLine2": "Suite 100",
                    "city": "Metropolis",
                    "postalCode": "12345",
                    "country": "US"
                  },
                  "organization": {
                    "organizationName": "Example Company",
                    "organizationType": "S Corporation"
                  }
                },
                {
                  "contactType": "billTo",
                  "contact": {
                    "email": "billing@example.com",
                    "firstName": "Jane",
                    "lastName": "Doe",
                    "phoneNumber": "+1 555 000-0002",
                    "companyName": "Sample Corp",
                    "website": "https://samplecorp.example",
                    "fullName": "Jane Doe"
                  },
                  "address": {
                    "addressLine1": "456 Elm Street",
                    "addressLine2": "Building B",
                    "city": "Gotham",
                    "region": "CA",
                    "postalCode": "90210",
                    "country": "US"
                  },
                  "organization": {
                    "organizationName": "Sample Corp",
                    "organizationType": "Corporation",
                    "organizationReference": "REF-001"
                  }
                }
              ],
              "dueDate": "2026-12-01T00:00:00.000Z",
              "invoiceNote": "Sample invoice note for reference.",
              "invoiceItems": [
                {
                  "productPath": "sample-product",
                  "quantity": 4,
                  "sku": "SKU-123",
                  "useCatalogPricing": true,
                  "display": "Sample Product Display Name",
                  "summary": "Short product summary here.",
                  "extendedItemDescription": "Extended product description with additional details."
                }
              ],
              "paymentMethod": "CARD",
              "mode": "TEST",
              "tagsJson": "{\"costCenter\": \"CC-1042\", \"purchaseOrder\": \"PO-2026-Q2-0042\"}"
            }
            """;

        const string mockResponse = """
            {
              "id": "ABCD0EF1GHIJKLMNOPQRSTUVWXYZ",
              "acquisitionTransactionId": "ABCD0EF1GHIJKLMNOPQRSTUVWXYZ",
              "companyName": "recipient@example.com",
              "createdOn": "2026-04-02T16:08:24Z",
              "currency": "USD",
              "dueDate": "2026-12-31T00:00:00.000Z",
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
              "status": "OPEN",
              "language": "en",
              "invoiceSecret": "TAX01ABCDEFGHIJ2KLMNOP3QRSTUV4WXYZABC5DEFGHIJKLMNOPQ",
              "invoiceType": "INVOICE",
              "orderReference": "ABC012345-6789-01234",
              "paymentReceiver": {
                "id": "AB0CD1EFGHIJKLMNOPQRSTUVW23X",
                "email": "invoicing@example.com",
                "firstName": "Invoice",
                "lastName": "Bot",
                "fullName": "Invoice Bot",
                "companyName": "Example Company",
                "phoneNumber": "+1 555 000-0001",
                "website": "https://example.com",
                "contactType": "PAYMENT_FACILITATOR",
                "contactServiceId": "contactServiceId",
                "contactOrganizationId": "contactOrganizationId"
              },
              "paymentReceiverAddress": {
                "id": "ABCDE01FGHIJK2LMNOP3QRST4UVW",
                "addressLine1": "789 Payment Lane",
                "addressLine2": "Suite 100",
                "city": "Springfield",
                "region": "IL",
                "postalCode": "54321",
                "country": "US",
                "addressServiceId": "addressServiceId"
              },
              "purchaser": {
                "id": "ABCDEF0GHIJKLMNO1PQRST2U3VWX",
                "email": "billing@example.com",
                "firstName": "Jane",
                "lastName": "Doe",
                "fullName": "Jane Doe",
                "companyName": "Sample Corp",
                "phoneNumber": "+1 555 000-0002",
                "website": "https://samplecorp.example",
                "contactType": "SHIP-TO",
                "contactServiceId": "contactServiceId",
                "contactOrganizationId": "contactOrganizationId"
              },
              "purchaserAddress": {
                "id": "ABCDEFGHI01JKLMNOPQRSTUVW2XY",
                "addressLine1": "456 Elm Street",
                "addressLine2": "Building B",
                "city": "Gotham",
                "region": "CA",
                "postalCode": "90210",
                "country": "US",
                "addressServiceId": "addressServiceId"
              },
              "purchaserOrganization": {
                "organizationId": "ORG0ABCDEF1GHIJ2KLMN3OPQRST45",
                "organizationName": "Sample Corp",
                "organizationType": "Corporation",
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
                "addressServiceId": "addressServiceId"
              },
              "receiverOrganization": {
                "organizationId": "ORGABCDEFGHIJKLMNOPQRST0U1VWX",
                "organizationName": "Example Company",
                "organizationType": "S Corporation",
                "organizationReference": "REF-001"
              },
              "shippingTotal": 0,
              "subTotal": 100,
              "siteId": "ABC0DE1GHIJ2",
              "taxRate": 6,
              "taxType": "US_SALES_TAX",
              "totalOrderValue": 106,
              "totalDiscountValue": 0,
              "totalTaxValue": 6,
              "version": "2",
              "notes": "Sample invoice note for reference.",
              "paymentInvoiceWebLink": "https://example.com/account/order/ABC012345-6789-01234/invoice/ABCD0EF1GHIJKLMNOPQRSTUVWXYZ",
              "paymentInvoicePdfLink": "https://example.com/account/order/ABC012345-6789-01234/invoice/ABCD0EF1GHIJKLMNOPQRSTUVWXYZ/pdf",
              "paymentInvoiceWebPayLink": "https://example.com/session/ABC012345-6789-01234/pay",
              "paymentCurrencyCode": "USD",
              "paymentOrderReference": "ABC012345-6789-01234",
              "paymentDueDate": "2026-12-01T00:00:00Z",
              "paymentTotals": {
                "payableTotalDisplay": "$106.00",
                "subTotalDisplay": "$100.00",
                "discountTotalDisplay": "$0.00",
                "taxTotalDisplay": "$6.00",
                "shippingTotalDisplay": "$0.00",
                "taxExemptionReason": "US_SALES_TAX",
                "payableTotal": 106,
                "subTotal": 100,
                "discountTotal": 0,
                "taxTotal": 6,
                "feesTotal": 0,
                "shippingTotal": 0,
                "incomeTotal": 0,
                "payoutFeesTotal": 0,
                "payoutTaxTotal": 0,
                "payoutTotal": 0
              },
              "tagsJson": "{\"costCenter\": \"CC-1042\", \"purchaseOrder\": \"PO-2026-Q2-0042\"}"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/invoices/paymentInvoice")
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

        var response = await Client.Invoices.CreateAsync(
            new InvoiceRequest
            {
                CurrencyCode = "USD",
                LanguageCode = "en",
                AutoConvertPaymentCurrency = true,
                Contacts = new List<InvoiceRequestContactsItem>()
                {
                    new InvoiceRequestContactsItem
                    {
                        ContactType = InvoiceRequestContactsItemContactType.DeliverTo,
                        Contact = new InvoiceRequestContact
                        {
                            Email = "recipient@example.com",
                            FirstName = "John",
                            LastName = "Smith",
                            PhoneNumber = "+1 555 000-0001",
                            CompanyName = "Example Company",
                            Website = "https://example.com",
                        },
                        Address = new InvoiceRequestContactsItemAddress
                        {
                            AddressLine1 = "123 Main Street",
                            AddressLine2 = "Suite 100",
                            City = "Metropolis",
                            PostalCode = "12345",
                            Country = "US",
                        },
                        Organization = new InvoiceRequestContactsItemOrganization
                        {
                            OrganizationName = "Example Company",
                            OrganizationType = "S Corporation",
                        },
                    },
                    new InvoiceRequestContactsItem
                    {
                        ContactType = InvoiceRequestContactsItemContactType.BillTo,
                        Contact = new InvoiceRequestContact
                        {
                            Email = "billing@example.com",
                            FirstName = "Jane",
                            LastName = "Doe",
                            PhoneNumber = "+1 555 000-0002",
                            CompanyName = "Sample Corp",
                            Website = "https://samplecorp.example",
                            FullName = "Jane Doe",
                        },
                        Address = new InvoiceRequestContactsItemAddress
                        {
                            AddressLine1 = "456 Elm Street",
                            AddressLine2 = "Building B",
                            City = "Gotham",
                            Region = "CA",
                            PostalCode = "90210",
                            Country = "US",
                        },
                        Organization = new InvoiceRequestContactsItemOrganization
                        {
                            OrganizationName = "Sample Corp",
                            OrganizationType = "Corporation",
                            OrganizationReference = "REF-001",
                        },
                    },
                },
                DueDate = DateTime.Parse(
                    "2026-12-01T00:00:00.000Z",
                    null,
                    DateTimeStyles.AdjustToUniversal
                ),
                InvoiceNote = "Sample invoice note for reference.",
                InvoiceItems = new List<InvoiceRequestInvoiceItemsItem>()
                {
                    new InvoiceRequestInvoiceItemsItem
                    {
                        ProductPath = "sample-product",
                        Quantity = 4,
                        Sku = "SKU-123",
                        UseCatalogPricing = true,
                        Display = "Sample Product Display Name",
                        Summary = "Short product summary here.",
                        ExtendedItemDescription =
                            "Extended product description with additional details.",
                    },
                },
                PaymentMethod = "CARD",
                Mode = InvoiceRequestMode.Test,
                TagsJson = "{\"costCenter\": \"CC-1042\", \"purchaseOrder\": \"PO-2026-Q2-0042\"}",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}

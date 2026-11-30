# Reference
## Accounts
<details><summary><code>client.Accounts.<a href="/src/DFS/Accounts/AccountsClient.cs">ListAsync</a>(ListAccountsRequest { ... }) -> WithRawResponseTask&lt;GetAllAccounts&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of your accounts.

If no parameters are sent, the operation will return an array of account IDs.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.ListAsync(
    new ListAccountsRequest
    {
        Email = "first.last@domain.com",
        Custom = "customKey",
        Global = "ab-Cd9e8F6ghiJ-Okl3M3n",
        OrderId = "aAB0cdefGHiJkL0m8n8OpQ",
        OrderReference = "ABC230906-7581-30108",
        SubscriptionId = "84a1bCDEf86g_-HijK_LMN",
        Products = "product-testing",
        Refunds = "true",
        Limit = 50,
        Page = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListAccountsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/DFS/Accounts/AccountsClient.cs">CreateAsync</a>(CreateOneAccountRequest { ... }) -> WithRawResponseTask&lt;CreateOneAccountResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new account object.

When you create an account, we recommend to include the customer's country. Some transactions may fail if you do not include it, as this field is required for specific payment methods.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.CreateAsync(
    new CreateOneAccountRequest
    {
        Contact = new CreateOneAccountRequestContact
        {
            First = "First",
            Last = "Last",
            Email = "first.last@domain.com",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateOneAccountRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/DFS/Accounts/AccountsClient.cs">RetrieveAsync</a>(RetrieveAccountsRequest { ... }) -> WithRawResponseTask&lt;GetOneAccount&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns the details of an account with the given `account_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.RetrieveAsync(
    new RetrieveAccountsRequest { AccountId = "abcDEFgHiJklM1N-3OP9q" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveAccountsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/DFS/Accounts/AccountsClient.cs">UpdateAsync</a>(UpdateOneAccountRequest { ... }) -> WithRawResponseTask&lt;UpdateOneAccountResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates an account by setting the values of the parameters passed. Any parameters not provided are left unchanged.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.UpdateAsync(new UpdateOneAccountRequest { AccountId = "account_id" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateOneAccountRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/DFS/Accounts/AccountsClient.cs">RetrieveAuthenticateAsync</a>(RetrieveAuthenticateAccountsRequest { ... }) -> WithRawResponseTask&lt;AuthenticateAccount&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns the URL of a customer's Account Management Portal.

To direct customers to land on the **Subscriptions** tab instead of the **Orders** tab, append <code>#/subscriptions</code> to the URL returned in the API response.       
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.RetrieveAuthenticateAsync(
    new RetrieveAuthenticateAccountsRequest { AccountId = "abcDEFgHiJklM1N-3OP9q" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveAuthenticateAccountsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Coupons
<details><summary><code>client.Coupons.<a href="/src/DFS/Coupons/CouponsClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;ListCouponsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns an array of all coupon path identifiers.

**Note:** Returns path identifiers only — not full coupon objects.
Use `GET /coupons/{coupon_id}` to retrieve full details for a specific
coupon. Expansion is not supported on this endpoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Coupons.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Coupons.<a href="/src/DFS/Coupons/CouponsClient.cs">CreateAsync</a>(CouponRequest { ... }) -> WithRawResponseTask&lt;CreateCouponsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new coupon or updates an existing one. The operation is
determined automatically based on whether the `coupon` path identifier
already exists — no separate update endpoint is required.

The `action` field in the response confirms which operation was
performed: `coupon.create` or `coupon.update`.

**Warning:** Including the `codes` array in an update request
permanently replaces all existing codes. Omit the `codes` field to
preserve existing codes.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Coupons.CreateAsync(
    new CouponRequest
    {
        Coupon = "summer-sale-2026",
        OrderLevelDiscount = true,
        Discount = new DiscountConfig
        {
            Type = DiscountConfigType.Flat,
            Amount = new DiscountConfigAmount
            {
                Usd = 10f,
                Eur = 9f,
                Gbp = 8f,
            },
        },
        Reason = new CouponRequestReason { En = "Summer Sale — $10 off your order" },
        Limit = 500,
        Available = new Availability { Start = "2026-06-01", End = "2026-08-31" },
        Codes = new List<string>() { "SUMMER10" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CouponRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Coupons.<a href="/src/DFS/Coupons/CouponsClient.cs">RetrieveAsync</a>(RetrieveCouponsRequest { ... }) -> WithRawResponseTask&lt;CouponResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns full details for a specific coupon by its path identifier.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Coupons.RetrieveAsync(new RetrieveCouponsRequest { CouponId = "summer-sale-2026" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveCouponsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Coupons.<a href="/src/DFS/Coupons/CouponsClient.cs">CreateCodesAsync</a>(AddCodesRequest { ... }) -> WithRawResponseTask&lt;AddCodesSuccessResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Adds new codes to an existing coupon. This operation is additive —
existing codes are preserved and the new codes are appended.

**Code handling**

- **Case:** Codes are normalized to uppercase on storage. `summer10`
  and `SUMMER10` are treated as the same code.
- **Duplicates:** Duplicate codes within a single request are
  accepted without error and echoed verbatim in the response, but
  storage silently dedupes to a single entry per unique
  (case-insensitive) code. Call
  `GET /coupons/{coupon_id}/codes` after a write to confirm the
  stored state.
- **Format:** Codes must contain only alphanumeric characters,
  hyphens, and underscores. Spaces and other special characters
  are rejected.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Coupons.CreateCodesAsync(
    new AddCodesRequest
    {
        CouponId = "summer-sale-2026",
        Codes = new List<string>() { "SUMMER10", "SUMMER20", "SUMMER30" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `AddCodesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Coupons.<a href="/src/DFS/Coupons/CouponsClient.cs">DeleteAsync</a>(DeleteCouponsRequest { ... }) -> WithRawResponseTask&lt;DeleteCouponSuccessResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Permanently deletes a coupon by its path identifier.

**Warning:** A coupon cannot be deleted while it has active codes.
Remove all codes first using `DELETE /coupons/{coupon_id}/codes`,
then delete the coupon.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Coupons.DeleteAsync(new DeleteCouponsRequest { CouponId = "summer-sale-2026" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteCouponsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Events
<details><summary><code>client.Events.<a href="/src/DFS/Events/EventsClient.cs">ListProcessedAsync</a>(ListProcessedEventsRequest { ... }) -> WithRawResponseTask&lt;GetEventsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of processed events within a specific time range.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.ListProcessedAsync(
    new ListProcessedEventsRequest
    {
        Begin = new DateOnly(2025, 1, 1),
        End = new DateOnly(2025, 1, 31),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListProcessedEventsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/DFS/Events/EventsClient.cs">ListUnprocessedAsync</a>(ListUnprocessedEventsRequest { ... }) -> WithRawResponseTask&lt;GetEventsResponseUnprocessed&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of unprocessed events within a specific time range.

After you retrieve a missed event, you can mark it as processed by posting to the `/events` endpoint.  
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.ListUnprocessedAsync(
    new ListUnprocessedEventsRequest
    {
        Begin = new DateOnly(2025, 1, 1),
        End = new DateOnly(2025, 1, 31),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListUnprocessedEventsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/DFS/Events/EventsClient.cs">UpdateAsync</a>(UpdateasingleeventRequest { ... }) -> WithRawResponseTask&lt;EventsUpdateResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Marks an event with the given `event_id` as either **processed** or **unprocessed**.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.UpdateAsync(
    new UpdateasingleeventRequest { EventId = "ABCDEFGHIJK1LMNOPQR2STUV3WXYZAB", Processed = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateasingleeventRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Invoices
<details><summary><code>client.Invoices.<a href="/src/DFS/Invoices/InvoicesClient.cs">CreateAsync</a>(InvoiceRequest { ... }) -> WithRawResponseTask&lt;InvoicePostResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates and finalizes a new invoice with custom contacts, items, pricing, and optional payment configuration.

This endpoint returns a detailed invoice object, including totals, payment URLs, and contact metadata, based on the request body provided.      
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoices.CreateAsync(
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
        DueDate = new DateTime(2026, 12, 01, 00, 00, 00, 000),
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
                ExtendedItemDescription = "Extended product description with additional details.",
            },
        },
        PaymentMethod = "CARD",
        Mode = InvoiceRequestMode.Test,
        TagsJson = "{\"costCenter\": \"CC-1042\", \"purchaseOrder\": \"PO-2026-Q2-0042\"}",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `InvoiceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Invoices.<a href="/src/DFS/Invoices/InvoicesClient.cs">RetrieveAsync</a>(RetrieveInvoicesRequest { ... }) -> WithRawResponseTask&lt;InvoiceGetResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the full details of an invoice using its unique `invoiceId`.

This endpoint returns all invoice metadata, contacts, items, organization info, and calculated financial totals including tax, discount, and shipping.    
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Invoices.RetrieveAsync(
    new RetrieveInvoicesRequest { InvoiceId = "ABCD0EF1GHIJKLMNOPQRSTUVWXYZ" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveInvoicesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Orders
<details><summary><code>client.Orders.<a href="/src/DFS/Orders/OrdersClient.cs">ListAsync</a>(ListOrdersRequest { ... }) -> WithRawResponseTask&lt;GetAllOrders&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of your orders by order ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Orders.ListAsync(
    new ListOrdersRequest
    {
        Begin = new DateOnly(2025, 1, 1),
        End = new DateOnly(2025, 1, 31),
        Products = "furious-falcon",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListOrdersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Orders.<a href="/src/DFS/Orders/OrdersClient.cs">UpdateAsync</a>(UpdateOrderTagsRequest { ... }) -> WithRawResponseTask&lt;UpdateOrderTagsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates order tags and attributes.

Active subscriptions with these attributes will automatically update to reflect the new tags and attributes.      
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Orders.UpdateAsync(
    new UpdateOrderTagsRequest
    {
        Orders = new List<UpdateOrderTagsRequestOrdersItem>()
        {
            new UpdateOrderTagsRequestOrdersItem { Order = "abcDEFgHiJklM1N-3OP9q" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateOrderTagsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Orders.<a href="/src/DFS/Orders/OrdersClient.cs">RetrieveAsync</a>(RetrieveOrdersRequest { ... }) -> WithRawResponseTask&lt;GetOrdersById&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the details of an order with the given `order_id`.

If you specify multiple order IDs in the request, the response will return an array with each order object.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Orders.RetrieveAsync(new RetrieveOrdersRequest { OrderId = "abcDEFgHiJklM1N-3OP9q" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveOrdersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Products
<details><summary><code>client.Products.<a href="/src/DFS/Products/ProductsClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;GetAllProducts&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of all product path IDs.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Products.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Products.<a href="/src/DFS/Products/ProductsClient.cs">CreateOrUpdateAsync</a>(CreateoneormorenewproductsRequest { ... }) -> WithRawResponseTask&lt;OneOf&lt;CreateProductsResponse, UpdateProductsResponse&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates products or updates existing products.

If you are creating products in bulk, you can add up to 300 at a time.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Products.CreateOrUpdateAsync(
    new CreateoneormorenewproductsRequest
    {
        Products = new List<CreateoneormorenewproductsRequestProductsItem>()
        {
            new CreateoneormorenewproductsRequestProductsItem
            {
                Product = "new-laptop",
                Display = new CreateoneormorenewproductsRequestProductsItemDisplay
                {
                    En = "New Laptop",
                },
                Pricing = new CreateoneormorenewproductsRequestProductsItemPricing
                {
                    Price = new CreateoneormorenewproductsRequestProductsItemPricingPrice
                    {
                        Usd = 444.99,
                        Eur = 899.99,
                    },
                    Trial = 14,
                    Interval = CreateoneormorenewproductsRequestProductsItemPricingInterval.Month,
                    IntervalLength = 1,
                    QuantityBehavior =
                        CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior.Allow,
                    PaymentCollected = true,
                    PaidTrial = false,
                    QuantityDiscounts = new Dictionary<
                        string,
                        OneOf<double, Dictionary<string, double>>
                    >()
                    {
                        { "10", 25 },
                    },
                    DiscountReason =
                        new CreateoneormorenewproductsRequestProductsItemPricingDiscountReason
                        {
                            En = "Seasonal Promotion",
                        },
                    DiscountDuration = 1,
                    ReminderNotification =
                        new CreateoneormorenewproductsRequestProductsItemPricingReminderNotification
                        {
                            Enabled = true,
                            Interval =
                                CreateoneormorenewproductsRequestProductsItemPricingReminderNotificationInterval.Day,
                            IntervalLength = 3,
                        },
                    OverdueNotification =
                        new CreateoneormorenewproductsRequestProductsItemPricingOverdueNotification
                        {
                            Enabled = true,
                            Interval =
                                CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval.Day,
                            IntervalLength = 3,
                            Amount = 10,
                        },
                    Cancellation =
                        new CreateoneormorenewproductsRequestProductsItemPricingCancellation
                        {
                            Interval =
                                CreateoneormorenewproductsRequestProductsItemPricingCancellationInterval.Month,
                            IntervalLength = 2,
                        },
                },
                Badge = new CreateoneormorenewproductsRequestProductsItemBadge
                {
                    En = "Best Value",
                },
                Rank = 1,
                Description = new CreateoneormorenewproductsRequestProductsItemDescription
                {
                    Summary = new CreateoneormorenewproductsRequestProductsItemDescriptionSummary
                    {
                        En = "A lightweight, high-performance laptop.",
                    },
                    Action = new CreateoneormorenewproductsRequestProductsItemDescriptionAction
                    {
                        En = "Buy now to experience unparalleled portability.",
                    },
                    Full = new CreateoneormorenewproductsRequestProductsItemDescriptionFull
                    {
                        En = "The New Laptop is designed for students and professionals on the go.",
                    },
                },
                Fulfillment = new CreateoneormorenewproductsRequestProductsItemFulfillment
                {
                    Instructions =
                        new CreateoneormorenewproductsRequestProductsItemFulfillmentInstructions
                        {
                            En = "Ships within 2-3 business days.",
                            Es = "Se envía en 2-3 días hábiles.",
                        },
                },
                Image = "https://example.com/images/new-laptop.jpg",
                Format = CreateoneormorenewproductsRequestProductsItemFormat.Digital,
                Sku = "sku-98765",
                Attributes = new CreateoneormorenewproductsRequestProductsItemAttributes
                {
                    Color = "Silver",
                    Storage = "512GB SSD",
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateoneormorenewproductsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Products.<a href="/src/DFS/Products/ProductsClient.cs">RetrieveAsync</a>(RetrieveProductsRequest { ... }) -> WithRawResponseTask&lt;GetProductsByPth&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the details of an existing product with the given `product_path`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Products.RetrieveAsync(new RetrieveProductsRequest { ProductPath = "premium-laptop" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveProductsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Products.<a href="/src/DFS/Products/ProductsClient.cs">DeleteAsync</a>(DeleteProductsRequest { ... }) -> WithRawResponseTask&lt;DeleteProductSuccessResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a product with the given `product_path`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Products.DeleteAsync(new DeleteProductsRequest { ProductPath = "premium-laptop" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteProductsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Products.<a href="/src/DFS/Products/ProductsClient.cs">PreviewTaxAsync</a>(TaxRequest { ... }) -> WithRawResponseTask&lt;TaxResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Preview estimated indirect taxes (VAT, GST, sales tax) for products before checkout.

Returns per-item details:
- `jurisdiction`, `taxType`, `taxRate`, `taxPercent`, `taxPrice`, and localized display amounts.

Send requests as one or more country/currency groups:
- U.S. groups: include `zip` at the **group level** to compute sales tax. If omitted, the response may return `taxRate: 0` and `taxPrice: 0`. ZIP is only supported at the group level.
- Pricing:


  - Virtual/non-catalog items: `pricing.price` is required.
  - Catalog items: if `pricing.price` (or `price`) is provided, it overrides the catalog price for the preview.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Products.PreviewTaxAsync(
    new TaxRequest
    {
        Groups = new List<TaxGroup>()
        {
            new TaxGroup
            {
                Country = "US",
                Currency = "USD",
                Zip = "35006",
                Items = new List<TaxGroupItem>()
                {
                    new TaxGroupItem
                    {
                        Product = "virtual-coaching",
                        Pricing = new TaxGroupItemPricing { Price = 299 },
                    },
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `TaxRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Quotes
<details><summary><code>client.Quotes.<a href="/src/DFS/Quotes/QuotesClient.cs">ListAsync</a>(ListQuotesRequest { ... }) -> WithRawResponseTask&lt;ListAllQuotesResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of your quotes.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.ListAsync(
    new ListQuotesRequest { CreatedEmail = "jane.doe@example.com", OnlyQuoteId = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListQuotesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Quotes.<a href="/src/DFS/Quotes/QuotesClient.cs">CreateAsync</a>(CreateQuoteRequest { ... }) -> WithRawResponseTask&lt;Quote&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new quote with an open status.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.CreateAsync(
    new CreateQuoteRequest
    {
        Items = new List<CreateQuoteRequestItemsItem>()
        {
            new CreateQuoteRequestItemsItem { Product = "add-on-subscription" },
        },
        Name = "Name of the quote",
        Recipient = new CreateQuoteRequestRecipient
        {
            Email = "jane.doe@example.com",
            First = "Jane",
            Last = "Doe",
        },
        RecipientAddress = new CreateQuoteRequestRecipientAddress
        {
            Country = "US",
            PostalCode = "12345",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateQuoteRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Quotes.<a href="/src/DFS/Quotes/QuotesClient.cs">RetrieveAsync</a>(RetrieveQuotesRequest { ... }) -> WithRawResponseTask&lt;Quote&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the details of an existing quote with the given `quote_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.RetrieveAsync(
    new RetrieveQuotesRequest { QuoteId = "AB1CD23EFG45H6IJKLMNOPQ78R9S" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveQuotesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Quotes.<a href="/src/DFS/Quotes/QuotesClient.cs">UpdateAsync</a>(UpdateQuoteRequest { ... }) -> WithRawResponseTask&lt;Quote&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates an existing quote with the given `quote_id` by setting the values of the request body passed. Any properties not provided will be left unchanged.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.UpdateAsync(
    new UpdateQuoteRequest
    {
        QuoteId = "AB1CD23EFG45H6IJKLMNOPQ78R9S",
        Currency = "USD",
        ExpirationDateDays = 30,
        FulfillmentTerm = UpdateQuoteRequestFulfillmentTerm.OnPayment,
        Items = new List<UpdateQuoteRequestItemsItem>()
        {
            new UpdateQuoteRequestItemsItem { Product = "add-on-subscription" },
        },
        Name = "Name of the quote",
        Recipient = new UpdateQuoteRequestRecipient
        {
            Email = "jane.doe@example.com",
            First = "Jane",
            Last = "Doe",
        },
        RecipientAddress = new UpdateQuoteRequestRecipientAddress
        {
            Country = "US",
            PostalCode = "12345",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateQuoteRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Quotes.<a href="/src/DFS/Quotes/QuotesClient.cs">CancelAsync</a>(CancelQuotesRequest { ... }) -> WithRawResponseTask&lt;Quote&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cancels a quote with the given `quote_id` and sets the status to `CANCELED`. Once canceled, the quote link is no longer available.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Quotes.CancelAsync(
    new CancelQuotesRequest { QuoteId = "AB1CD23EFG45H6IJKLMNOPQ78R9S" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CancelQuotesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Returns
<details><summary><code>client.Returns.<a href="/src/DFS/Returns/ReturnsClient.cs">CreateAsync</a>(PostReturnsRequest { ... }) -> WithRawResponseTask&lt;PostReturnsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates an order return request for full, partial, or combined refunds and returns processing details for each requested return.

Use the **Examples** dropdown in the **Try It!** panel to select a request body:



  | Example           | Description                                                                                         |
  |-------------------|-----------------------------------------------------------------------------------------------------|
  | **Full return**   | Submits a full refund for the specified order, returning 100% of its value without item‑level details. |
  | **Partial return**| Issues a partial refund for the specified order, refunding only the listed items and amounts.       |
  | **Combined return**| Mixes modes: one order is fully refunded, while another gets a partial refund on specified items.  |
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Returns.CreateAsync(
    new PostReturnsRequest
    {
        Returns = new List<PostReturnsRequestReturnsItem>()
        {
            new PostReturnsRequestReturnsItem
            {
                Order = "abCdE1FGH2Hij3KLMnOpqR",
                Reason = PostReturnsRequestReturnsItemReason.DuplicateOrder,
                Note = "As requested by customer",
                Notification = PostReturnsRequestReturnsItemNotification.Original,
                RefundType = PostReturnsRequestReturnsItemRefundType.Full,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PostReturnsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Returns.<a href="/src/DFS/Returns/ReturnsClient.cs">RetrieveAsync</a>(RetrieveReturnsRequest { ... }) -> WithRawResponseTask&lt;GetReturnsResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the details of one or more returns.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Returns.RetrieveAsync(
    new RetrieveReturnsRequest { ReturnId = "aBCDE12fGH3iJkL4mNOpqr" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveReturnsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Subscriptions
<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">ListAsync</a>(ListSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;GetAllSubscriptionsInstancesResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of all subscription IDs.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.ListAsync(
    new ListSubscriptionsRequest
    {
        AccountId = "abCdE1FGH2Hij3KLMnOpqR",
        Begin = new DateOnly(2025, 1, 1),
        End = new DateOnly(2025, 12, 31),
        Products = "product-12345",
        Page = 1,
        Limit = 50,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">UpdateAsync</a>(UpdateSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;UpdateSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates active subscriptions, including product changes, discounts, add-ons, renewal settings, and more.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.UpdateAsync(
    new UpdateSubscriptionsRequest
    {
        Subscriptions = new List<UpdateSubscriptionsRequestSubscriptionsItem>()
        {
            new UpdateSubscriptionsRequestSubscriptionsItem
            {
                Subscription = "aBCDE12fGH3iJkL4mNOpqr",
                Product = "new-monthly-subscription",
                Quantity = 1,
                Coupons = new List<string>() { "coupon_code" },
                Prorate = true,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">EstimateAsync</a>(EstimateSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;EstimateSubscriptionSuccessResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Generates a preview of the estimated charges, credits, or refunds for a subscription before making any changes.

This endpoint returns a prorated estimate for only one subscription per request.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.EstimateAsync(
    new EstimateSubscriptionsRequest
    {
        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
        Product = "hulu",
        Quantity = 1,
        Pricing = new EstimateSubscriptionsRequestPricing
        {
            Price = new EstimateSubscriptionsRequestPricingPrice { Usd = 50, Eur = 45 },
        },
        Addons = new List<EstimateSubscriptionsRequestAddonsItem>()
        {
            new EstimateSubscriptionsRequestAddonsItem
            {
                Product = "extra-storage",
                Quantity = 2,
                Pricing = new EstimateSubscriptionsRequestAddonsItemPricing
                {
                    Price = new EstimateSubscriptionsRequestAddonsItemPricingPrice
                    {
                        Usd = 5,
                        Eur = 4.5,
                    },
                },
            },
        },
        Prorate = true,
        Coupons = new List<string>() { "20AMOFF" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `EstimateSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">TransferAsync</a>(TransferSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;TransferSubscriptionSuccessResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Transfers up to 20 subscriptions from a source account to a target account within the same `siteId`.



  - `sourceAccountId` and `targetAccountId` (if provided) must reference the same `siteId`.
  - A maximum of 20 subscriptions can be transferred per request.


In the “Try It!” panel, open the **EXAMPLES** dropdown to select a request example:



  | **Request example**             | **When to use it**                                                                                          |
  | ---------------------------- | ---------------------------------------------------------------------------------------------------------- |
  | New Account Transfer     | Create a new target account **and** transfer subscriptions in one call.                                     |
  | Existing Account Transfer | Transfer subscriptions to an **existing** target account.                                                  |
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.TransferAsync(
    new TransferSubscriptionsRequest
    {
        InitiatedBy = "first.last@domain.com",
        SourceAccountId = "aAB0cdefGHiJkL0m8n8OpQ",
        TargetAccount = new TransferSubscriptionsRequestTargetAccount
        {
            Email = "first.last@domain.com",
            Account = new TransferSubscriptionsRequestTargetAccountAccount
            {
                FirstName = "First",
                LastName = "Last",
                Company = "Company Name",
                Phone = "555-555-5555",
                Language = "en",
                Address = new TransferSubscriptionsRequestTargetAccountAccountAddress
                {
                    Line1 = "123 Main Street",
                    City = "Santa Barbara",
                    Region = "US-CA",
                    Country = "US",
                    PostalCode = "93101",
                },
            },
        },
        Subscriptions = new List<string>() { "1abc2DE_FGhIjKLm3NoPQR", "12cDfgHIjKLmNOPqRs_tUV" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `TransferSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">RetrieveAsync</a>(RetrieveSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;GetASubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the details of a subscription with the given `subscription_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.RetrieveAsync(
    new RetrieveSubscriptionsRequest
    {
        SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR",
        AccountId = "abCdE1FGH2Hij3KLMnOpqR",
        Begin = new DateOnly(2025, 1, 1),
        End = new DateOnly(2025, 12, 31),
        Products = "product-12345",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">CancelAsync</a>(CancelSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;CancelSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Cancels an active subscription with the given `subscription_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.CancelAsync(
    new CancelSubscriptionsRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CancelSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">ListEntriesAsync</a>(ListEntriesSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;SubscriptionEntriesResponseItem&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns an array of order objects associated with the given `subscription_id`.

Each order object provides detailed information about transactions related to the subscription, including:
- **Original Order**: The initial purchase associated with the subscription.
- **Rebills**: Recurring transactions for subscription renewals.
- **Prorations and Edits**: Transactions related to prorated adjustments or subscription changes.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.ListEntriesAsync(
    new ListEntriesSubscriptionsRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListEntriesSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">RebillAsync</a>(ChargeSubscriptionRequest { ... }) -> WithRawResponseTask&lt;ChargeSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Charges a customer for their [managed subscription](https://developer.fastspring.com/docs/managed-subscriptions-and-usage-based-billing).

This API processes charges immediately and sends notifications to the customer. It is used for managed subscriptions that rely on seller actions for charges, reminders, and deactivation, with no internal subscription date tracking.

For large rebill volumes (e.g., January 1st annual renewals), we recommend to divide workloads into batches and call the endpoint sequentially, waiting for each batch to complete.Partial failures in a batch are detailed in the response for each subscription.

**Note:** Routine payment failures (e.g., insufficient funds, soft decline) are now returned with a `200` status instead of `400`. The per-subscription `result` field indicates whether that subscription succeeded or failed; see the `error` object for failure details. `400` is now reserved for requests that were rejected outright — a hard decline blocking retry until the payment method is updated, or a subscription that has exceeded its max retry limit.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.RebillAsync(
    new ChargeSubscriptionRequest
    {
        Subscriptions = new List<ChargeSubscriptionRequestSubscriptionsItem>()
        {
            new ChargeSubscriptionRequestSubscriptionsItem { Subscription = "subscription-id" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ChargeSubscriptionRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">PauseAsync</a>(PauseSubscriptionRequest { ... }) -> WithRawResponseTask&lt;PauseSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Pauses a subscription with the given `subscription_id`.

The subscription pauses on the next billing cycle date and transitions to a "paused" status instead of charging the customer.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.PauseAsync(
    new PauseSubscriptionRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR", PausePeriodCount = 2 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PauseSubscriptionRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">ResumeAsync</a>(ResumeSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;ResumeSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Resumes a subscription that has been scheduled for a pause.

If you cancel an upcoming pause, FastSpring will immediately charge the customer and start a new billing cycle.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.ResumeAsync(
    new ResumeSubscriptionsRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ResumeSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">ConvertAsync</a>(ConvertSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;ConvertExpiredTrialWithoutPaymentMethodResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a session that allows a buyer to reactivate a trial subscription and convert it to a paid subscription.

**Preconditions:**

- The subscription is a trial without any payment method added.
- The subscription was deactivated because the trial period ended without a payment method being added.
- The subscription conversion period is still active.
- Conversion is enabled for the subscription.
- The reactivation request is made within the allowed conversion period: Deactivation date + conversion days <= API call date.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.ConvertAsync(
    new ConvertSubscriptionsRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ConvertSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.<a href="/src/DFS/Subscriptions/SubscriptionsClient.cs">ListHistoryAsync</a>(ListHistorySubscriptionsRequest { ... }) -> WithRawResponseTask&lt;SubscriptionHistoryResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns an array of subscription plan change history entries, detailing what changed, when the change occurred, and how it was modified.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.ListHistoryAsync(
    new ListHistorySubscriptionsRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListHistorySubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Webhooks
<details><summary><code>client.Webhooks.<a href="/src/DFS/Webhooks/WebhooksClient.cs">UpdateKeySecretAsync</a>(UpdateKeySecretWebhooksRequest { ... }) -> WithRawResponseTask&lt;UpdateKeySecretWebhooksResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the HMAC secret for a webhook endpoint.


The HMAC secret is a key used to create an encrypted hash of the webhook payload, ensuring the integrity and authenticity of messages sent to your webhook URL.


Ensure your server can decrypt messages with the new HMAC key before
updating. Discard the old HMAC secret after the update is completed.


Visit our [Message Security](https://developer.fastspring.com/reference/message-security) section for more details on how to use this HMAC secret.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.UpdateKeySecretAsync(
    new UpdateKeySecretWebhooksRequest
    {
        Url = "https://example.com/webhook-endpoint",
        HmacSecret = "newHmacSecret123456789",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateKeySecretWebhooksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Coupons Codes
<details><summary><code>client.Coupons.Codes.<a href="/src/DFS/Coupons/Codes/CodesClient.cs">ListAsync</a>(ListCodesRequest { ... }) -> WithRawResponseTask&lt;CouponCodesResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all codes associated with a coupon.

**Note:** Use this endpoint to retrieve the full list of codes for
coupons with more than 1,000 codes. The `GET /coupons/{coupon_id}`
endpoint returns a maximum of 1,000 codes.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Coupons.Codes.ListAsync(new ListCodesRequest { CouponId = "summer-sale-2026" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCodesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Coupons.Codes.<a href="/src/DFS/Coupons/Codes/CodesClient.cs">DeleteAsync</a>(DeleteCodesRequest { ... }) -> WithRawResponseTask&lt;DeleteCodesSuccessResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Permanently deletes all codes for a coupon.

**Warning:** After this operation, the coupon will have no active
codes and cannot be applied at checkout until new codes are added
via `POST /coupons/{coupon_id}`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Coupons.Codes.DeleteAsync(new DeleteCodesRequest { CouponId = "summer-sale-2026" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteCodesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Data V1
<details><summary><code>client.Data.V1.<a href="/src/DFS/Data/V1/V1Client.cs">GenerateSubscriptionReportAsync</a>(GenerateSubscriptionReportRequest { ... }) -> WithRawResponseTask&lt;OneOf&lt;PostSubscriptionSyncResponse, PostSubscriptionAsyncResponse&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Generates a subscription report.

You can apply filters on date range, country name, product name, and product path. For each filtered variable, you can define the columns you want to include in your report and how to group results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Data.V1.GenerateSubscriptionReportAsync(
    new GenerateSubscriptionReportRequest
    {
        Filter = new GenerateSubscriptionReportRequestFilter
        {
            StartDate = new DateOnly(2026, 10, 1),
            EndDate = new DateOnly(2026, 10, 31),
        },
        ReportColumns = new List<string>() { "product_path", "subscribers", "mrr" },
        GroupBy = new List<string>() { "product_path" },
        PageCount = 10,
        PageNumber = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GenerateSubscriptionReportRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Data.V1.<a href="/src/DFS/Data/V1/V1Client.cs">GenerateRevenueReportAsync</a>(GenerateRevenueReportRequest { ... }) -> WithRawResponseTask&lt;OneOf&lt;PostRevenueSyncResponse, PostRevenueAsyncResponse&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Generates a revenue report.

You can apply filters on date range, country name, product name, and product path. For each filtered variable, you can define the columns you want to include in your report and how to group results.  
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Data.V1.GenerateRevenueReportAsync(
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
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GenerateRevenueReportRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Data V1 Jobs
<details><summary><code>client.Data.V1.Jobs.<a href="/src/DFS/Data/V1/Jobs/JobsClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;IEnumerable&lt;GetJobsResponseItem&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a list of all jobs and their status.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Data.V1.Jobs.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Data.V1.Jobs.<a href="/src/DFS/Data/V1/Jobs/JobsClient.cs">RetrieveAsync</a>(RetrieveJobsRequest { ... }) -> WithRawResponseTask&lt;GetJobIdResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns the details of an existing job with the given `job_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Data.V1.Jobs.RetrieveAsync(
    new RetrieveJobsRequest { JobId = "JOBABCDEFGHIJKLMNOPQRS1TUVWX" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveJobsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Data V1 Util
<details><summary><code>client.Data.V1.Util.<a href="/src/DFS/Data/V1/Util/UtilClient.cs">ResetCacheAsync</a>() -> WithRawResponseTask&lt;string&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Resets the cache for data service endpoints.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Data.V1.Util.ResetCacheAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Data V1 Downloads
<details><summary><code>client.Data.V1.Downloads.<a href="/src/DFS/Data/V1/Downloads/DownloadsClient.cs">RetrieveAsync</a>(RetrieveDownloadsRequest { ... }) -> WithRawResponseTask&lt;string&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Downloads a report with the given `job_id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Data.V1.Downloads.RetrieveAsync(new RetrieveDownloadsRequest { JobId = "job_id" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveDownloadsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Products Offers
<details><summary><code>client.Products.Offers.<a href="/src/DFS/Products/Offers/OffersClient.cs">RetrieveAsync</a>(RetrieveOffersRequest { ... }) -> WithRawResponseTask&lt;GetAllOffersforProductByOfferTypeSuccessResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves product offers based on a specific `product_path` and offer type.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Products.Offers.RetrieveAsync(
    new RetrieveOffersRequest { ProductPath = "basic-laptop" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveOffersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Products.Offers.<a href="/src/DFS/Products/Offers/OffersClient.cs">CreateOrUpdateAsync</a>(CreateorupdateProductOffersRequest { ... }) -> WithRawResponseTask&lt;ProductOffersResponses&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates product offers or updates existing product offers.

You can configure product offers to enhance the customer shopping experience by suggesting complementary or alternative products.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Products.Offers.CreateOrUpdateAsync(
    new CreateorupdateProductOffersRequest
    {
        ProductPath = "premium-laptop",
        Products = new List<CreateorupdateProductOffersRequestProductsItem>()
        {
            new CreateorupdateProductOffersRequestProductsItem
            {
                Product = "premium-keyboard",
                Offers = new List<CreateorupdateProductOffersRequestProductsItemOffersItem>()
                {
                    new CreateorupdateProductOffersRequestProductsItemOffersItem
                    {
                        Type =
                            CreateorupdateProductOffersRequestProductsItemOffersItemType.CrossSell,
                        Display =
                            new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                            {
                                En =
                                    "Discover our complementary products to maximize your results.",
                            },
                        Items = new List<string>() { "wireless-mouse", "keyboard-cover" },
                    },
                    new CreateorupdateProductOffersRequestProductsItemOffersItem
                    {
                        Type = CreateorupdateProductOffersRequestProductsItemOffersItemType.Addon,
                        Display =
                            new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                            {
                                En = "Enhance your experience with additional features.",
                            },
                        Items = new List<string>() { "extra-storage" },
                    },
                    new CreateorupdateProductOffersRequestProductsItemOffersItem
                    {
                        Type = CreateorupdateProductOffersRequestProductsItemOffersItemType.Upsell,
                        Display =
                            new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                            {
                                En = "Upgrade to the premium version for more features.",
                            },
                        Items = new List<string>() { "premium-laptop" },
                    },
                    new CreateorupdateProductOffersRequestProductsItemOffersItem
                    {
                        Type =
                            CreateorupdateProductOffersRequestProductsItemOffersItemType.Downsell,
                        Display =
                            new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
                            {
                                En = "Switch to a more affordable version of the product.",
                            },
                        Items = new List<string>() { "basic-laptop" },
                    },
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateorupdateProductOffersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Products Price
<details><summary><code>client.Products.Price.<a href="/src/DFS/Products/Price/PriceClient.cs">ListAsync</a>(ListPriceRequest { ... }) -> WithRawResponseTask&lt;GetAllProductPriceSuccessResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns all prices for all products, including product discount details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Products.Price.ListAsync(new ListPriceRequest { Country = "US", Currency = "USD" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPriceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Products.Price.<a href="/src/DFS/Products/Price/PriceClient.cs">RetrieveAsync</a>(RetrievePriceRequest { ... }) -> WithRawResponseTask&lt;GetProductPriceSuccessResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves prices for a specific product with the given `product_path`, including product discount details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Products.Price.RetrieveAsync(
    new RetrievePriceRequest
    {
        ProductPath = "basic-laptop",
        Country = "US",
        Currency = "USD",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrievePriceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Subscriptions Coterm
<details><summary><code>client.Subscriptions.Coterm.<a href="/src/DFS/Subscriptions/Coterm/CotermClient.cs">CreateAsync</a>(CreateCoTermGroupRequest { ... }) -> WithRawResponseTask&lt;CoTermCreateResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new co-term group for eligible subscriptions under the same account.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.Coterm.CreateAsync(
    new CreateCoTermGroupRequest
    {
        AccountId = "Mn7Op8Qr9St0Uv1Wx2Yz3A",
        CoTermGroup = new CreateCoTermGroupRequestCoTermGroup(),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCoTermGroupRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.Coterm.<a href="/src/DFS/Subscriptions/Coterm/CotermClient.cs">RetrieveAsync</a>(RetrieveCotermRequest { ... }) -> WithRawResponseTask&lt;CoTermDetailResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves details for a specific co-term group using its ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.Coterm.RetrieveAsync(
    new RetrieveCotermRequest { CotermGroupId = "X_yZ1a2Bc3De4Fg5Hi6JkL" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveCotermRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.Coterm.<a href="/src/DFS/Subscriptions/Coterm/CotermClient.cs">UpdateAsync</a>(UpdateCoTermGroupRequest { ... }) -> WithRawResponseTask&lt;CoTermUpdateResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Add or remove subscriptions from an existing co-term group.

Use the `action` parameter to specify "ADD" or "REMOVE".
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.Coterm.UpdateAsync(
    new UpdateCoTermGroupRequest
    {
        CotermGroupId = "X_yZ1a2Bc3De4Fg5Hi6JkL",
        Action = UpdateCoTermGroupRequestAction.Add,
        Subscriptions = new List<string>() { "Fg2Hi3Jk4Lm5No6Pq7Rs8T" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateCoTermGroupRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.Coterm.<a href="/src/DFS/Subscriptions/Coterm/CotermClient.cs">DeleteAsync</a>(DeleteCotermRequest { ... }) -> WithRawResponseTask&lt;CoTermDeleteResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Dissolves the co-term group. 

Subscriptions are ungrouped and their status is set to "Opted Out". This does not cancel the subscriptions, only the grouping.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.Coterm.DeleteAsync(
    new DeleteCotermRequest { CotermGroupId = "X_yZ1a2Bc3De4Fg5Hi6JkL" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteCotermRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.Coterm.<a href="/src/DFS/Subscriptions/Coterm/CotermClient.cs">EstimateAsync</a>(EstimateCotermRequest { ... }) -> WithRawResponseTask&lt;CoTermEstimateResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Calculates proration, tax, and next charge amounts for a co-term group without executing the changes.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.Coterm.EstimateAsync(
    new EstimateCotermRequest { CotermGroupId = "X_yZ1a2Bc3De4Fg5Hi6JkL" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `EstimateCotermRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.Coterm.<a href="/src/DFS/Subscriptions/Coterm/CotermClient.cs">ExecuteAsync</a>(ExecuteCotermRequest { ... }) -> WithRawResponseTask&lt;CoTermExecutionResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Finalizes the co-term group and applies billing changes.

This operation generates an Order ID and returns the new aligned billing period dates for the group.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.Coterm.ExecuteAsync(
    new ExecuteCotermRequest { CotermGroupId = "X_yZ1a2Bc3De4Fg5Hi6JkL" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ExecuteCotermRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Subscriptions ProformaInvoice
<details><summary><code>client.Subscriptions.ProformaInvoice.<a href="/src/DFS/Subscriptions/ProformaInvoice/ProformaInvoiceClient.cs">CreateAsync</a>(CreateProformaInvoiceRequest { ... }) -> WithRawResponseTask&lt;ProformaCreateInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new proforma invoice that reflects changes you want to make to a subscription.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.ProformaInvoice.CreateAsync(
    new CreateProformaInvoiceRequest
    {
        Subscription = "1abc2DE_FGhIjKLm3NoPQR",
        Product = "subscription1monthly",
        Prorate = false,
        Quantity = 2,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateProformaInvoiceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.ProformaInvoice.<a href="/src/DFS/Subscriptions/ProformaInvoice/ProformaInvoiceClient.cs">RetrieveAsync</a>(RetrieveProformaInvoiceRequest { ... }) -> WithRawResponseTask&lt;ProformaInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a proforma invoice for the given `subscription_id`.

The invoice FastSpring returns provides an estimate of charges for the upcoming billing period, without taking into account any proposed changes to the plan.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.ProformaInvoice.RetrieveAsync(
    new RetrieveProformaInvoiceRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveProformaInvoiceRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Subscriptions CancelSurvey
<details><summary><code>client.Subscriptions.CancelSurvey.<a href="/src/DFS/Subscriptions/CancelSurvey/CancelSurveyClient.cs">RetrieveAsync</a>(RetrieveCancelSurveyRequest { ... }) -> WithRawResponseTask&lt;OneOf&lt;CancelSurveyReasonsResponse, CancelSurveyRecordedResponse&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the cancel survey state for a specific `subscriptionId`.
- If the subscription is **active**, returns the full list of cancel reasons for display.

- If the subscription is **already canceled**, returns the selected reason, feedback, and language used during cancellation.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.CancelSurvey.RetrieveAsync(
    new RetrieveCancelSurveyRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetrieveCancelSurveyRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Subscriptions CancelSurvey Response
<details><summary><code>client.Subscriptions.CancelSurvey.Response.<a href="/src/DFS/Subscriptions/CancelSurvey/Response/ResponseClient.cs">CreateAsync</a>(CreateResponseRequest { ... }) -> WithRawResponseTask&lt;CreateResponseResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates or updates a cancel survey for a subscription.

Either `reasonId` or `reasonName` can be provided, but `reasonId` takes precedence. 
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.CancelSurvey.Response.CreateAsync(
    new CreateResponseRequest
    {
        Subscription = "aBCDE12fGH3iJkL4mNOpqr",
        CancelSurvey = new CreateResponseRequestCancelSurvey
        {
            ReasonId = CreateResponseRequestCancelSurveyReasonId.One,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateResponseRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Subscriptions.CancelSurvey.Response.<a href="/src/DFS/Subscriptions/CancelSurvey/Response/ResponseClient.cs">QueryAsync</a>(QueryResponseRequest { ... }) -> WithRawResponseTask&lt;QueryResponseResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns a paginated list of cancel survey responses submitted within a specific date range.

Results can be filtered by `startDate`, `endDate`, and optionally by `productPath`.

Supports sorting by `creationTime` or `reasonId`, in ascending or descending order.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Subscriptions.CancelSurvey.Response.QueryAsync(
    new QueryResponseRequest
    {
        StartDate = new DateTime(2025, 01, 01, 00, 00, 00, 000),
        EndDate = new DateTime(2026, 01, 31, 23, 59, 59, 000),
        Pagination = new QueryResponseRequestPagination { Limit = 30, Offset = 0 },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `QueryResponseRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>


using DFS.Core;
using global::System.Text.Json;

namespace DFS;

public partial class InvoicesClient : IInvoicesClient
{
    private readonly RawClient _client;

    internal InvoicesClient(RawClient client)
    {
        _client = client;
    }

    private async Task<WithRawResponse<InvoicePostResponse>> CreateAsyncCore(
        InvoiceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new DFS.Core.QueryStringBuilder.Builder(capacity: 0)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new DFS.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Post,
                    Path = "invoices/paymentInvoice",
                    Body = request,
                    QueryString = _queryString,
                    Headers = _headers,
                    ContentType = "application/json",
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<InvoicePostResponse>(responseBody)!;
                return new WithRawResponse<InvoicePostResponse>()
                {
                    Data = responseData,
                    RawResponse = new DFS.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new DFSApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new DFS.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new DFS.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 403:
                        throw new ForbiddenError(
                            JsonUtils.Deserialize<AuthFailureResponse>(responseBody),
                            rawResponse: new DFS.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 429:
                        throw new TooManyRequestsError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new DFS.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 500:
                        throw new InternalServerError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new DFS.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new DFSApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new DFS.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async Task<WithRawResponse<InvoiceGetResponse>> RetrieveAsyncCore(
        RetrieveInvoicesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new DFS.Core.QueryStringBuilder.Builder(capacity: 0)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new DFS.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Get,
                    Path = string.Format(
                        "invoices/{0}",
                        ValueConvert.ToPathParameterString(request.InvoiceId)
                    ),
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<InvoiceGetResponse>(responseBody)!;
                return new WithRawResponse<InvoiceGetResponse>()
                {
                    Data = responseData,
                    RawResponse = new DFS.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new DFSApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new DFS.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new DFS.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 403:
                        throw new ForbiddenError(
                            JsonUtils.Deserialize<AuthFailureResponse>(responseBody),
                            rawResponse: new DFS.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 404:
                        throw new NotFoundError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new DFS.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 429:
                        throw new TooManyRequestsError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new DFS.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 500:
                        throw new InternalServerError(
                            JsonUtils.Deserialize<object>(responseBody),
                            rawResponse: new DFS.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new DFSApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new DFS.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    /// <summary>
    /// Creates and finalizes a new invoice with custom contacts, items, pricing, and optional payment configuration.
    ///
    /// This endpoint returns a detailed invoice object, including totals, payment URLs, and contact metadata, based on the request body provided.
    /// </summary>
    /// <example><code>
    /// await client.Invoices.CreateAsync(
    ///     new InvoiceRequest
    ///     {
    ///         CurrencyCode = "USD",
    ///         LanguageCode = "en",
    ///         AutoConvertPaymentCurrency = true,
    ///         Contacts = new List&lt;InvoiceRequestContactsItem&gt;()
    ///         {
    ///             new InvoiceRequestContactsItem
    ///             {
    ///                 ContactType = InvoiceRequestContactsItemContactType.DeliverTo,
    ///                 Contact = new InvoiceRequestContact
    ///                 {
    ///                     Email = "recipient@example.com",
    ///                     FirstName = "John",
    ///                     LastName = "Smith",
    ///                     PhoneNumber = "+1 555 000-0001",
    ///                     CompanyName = "Example Company",
    ///                     Website = "https://example.com",
    ///                 },
    ///                 Address = new InvoiceRequestContactsItemAddress
    ///                 {
    ///                     AddressLine1 = "123 Main Street",
    ///                     AddressLine2 = "Suite 100",
    ///                     City = "Metropolis",
    ///                     PostalCode = "12345",
    ///                     Country = "US",
    ///                 },
    ///                 Organization = new InvoiceRequestContactsItemOrganization
    ///                 {
    ///                     OrganizationName = "Example Company",
    ///                     OrganizationType = "S Corporation",
    ///                 },
    ///             },
    ///             new InvoiceRequestContactsItem
    ///             {
    ///                 ContactType = InvoiceRequestContactsItemContactType.BillTo,
    ///                 Contact = new InvoiceRequestContact
    ///                 {
    ///                     Email = "billing@example.com",
    ///                     FirstName = "Jane",
    ///                     LastName = "Doe",
    ///                     PhoneNumber = "+1 555 000-0002",
    ///                     CompanyName = "Sample Corp",
    ///                     Website = "https://samplecorp.example",
    ///                     FullName = "Jane Doe",
    ///                 },
    ///                 Address = new InvoiceRequestContactsItemAddress
    ///                 {
    ///                     AddressLine1 = "456 Elm Street",
    ///                     AddressLine2 = "Building B",
    ///                     City = "Gotham",
    ///                     Region = "CA",
    ///                     PostalCode = "90210",
    ///                     Country = "US",
    ///                 },
    ///                 Organization = new InvoiceRequestContactsItemOrganization
    ///                 {
    ///                     OrganizationName = "Sample Corp",
    ///                     OrganizationType = "Corporation",
    ///                     OrganizationReference = "REF-001",
    ///                 },
    ///             },
    ///         },
    ///         DueDate = new DateTime(2026, 12, 01, 00, 00, 00, 000),
    ///         InvoiceNote = "Sample invoice note for reference.",
    ///         InvoiceItems = new List&lt;InvoiceRequestInvoiceItemsItem&gt;()
    ///         {
    ///             new InvoiceRequestInvoiceItemsItem
    ///             {
    ///                 ProductPath = "sample-product",
    ///                 Quantity = 4,
    ///                 Sku = "SKU-123",
    ///                 UseCatalogPricing = true,
    ///                 Display = "Sample Product Display Name",
    ///                 Summary = "Short product summary here.",
    ///                 ExtendedItemDescription = "Extended product description with additional details.",
    ///             },
    ///         },
    ///         PaymentMethod = "CARD",
    ///         Mode = InvoiceRequestMode.Test,
    ///         TagsJson = "{\"costCenter\": \"CC-1042\", \"purchaseOrder\": \"PO-2026-Q2-0042\"}",
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<InvoicePostResponse> CreateAsync(
        InvoiceRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<InvoicePostResponse>(
            CreateAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Retrieves the full details of an invoice using its unique `invoiceId`.
    ///
    /// This endpoint returns all invoice metadata, contacts, items, organization info, and calculated financial totals including tax, discount, and shipping.
    /// </summary>
    /// <example><code>
    /// await client.Invoices.RetrieveAsync(
    ///     new RetrieveInvoicesRequest { InvoiceId = "ABCD0EF1GHIJKLMNOPQRSTUVWXYZ" }
    /// );
    /// </code></example>
    public WithRawResponseTask<InvoiceGetResponse> RetrieveAsync(
        RetrieveInvoicesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<InvoiceGetResponse>(
            RetrieveAsyncCore(request, options, cancellationToken)
        );
    }
}

using DFS;
using DFS.Core;
using global::System.Text.Json;

namespace DFS.Products;

public partial class OffersClient : IOffersClient
{
    private readonly RawClient _client;

    internal OffersClient(RawClient client)
    {
        _client = client;
    }

    private async Task<
        WithRawResponse<GetAllOffersforProductByOfferTypeSuccessResponse>
    > RetrieveAsyncCore(
        RetrieveOffersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new DFS.Core.QueryStringBuilder.Builder(capacity: 1)
            .Add("type", request.Type)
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
                        "products/offers/{0}",
                        ValueConvert.ToPathParameterString(request.ProductPath)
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
                var responseData =
                    JsonUtils.Deserialize<GetAllOffersforProductByOfferTypeSuccessResponse>(
                        responseBody
                    )!;
                return new WithRawResponse<GetAllOffersforProductByOfferTypeSuccessResponse>()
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
                    case 400:
                        throw new BadRequestError(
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

    private async Task<WithRawResponse<ProductOffersResponses>> CreateOrUpdateAsyncCore(
        CreateorupdateProductOffersRequest request,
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
                    Path = string.Format(
                        "products/offers/{0}",
                        ValueConvert.ToPathParameterString(request.ProductPath)
                    ),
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
                var responseData = JsonUtils.Deserialize<ProductOffersResponses>(responseBody)!;
                return new WithRawResponse<ProductOffersResponses>()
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
                    case 400:
                        throw new BadRequestError(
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
    /// Retrieves product offers based on a specific `product_path` and offer type.
    /// </summary>
    /// <example><code>
    /// await client.Products.Offers.RetrieveAsync(
    ///     new RetrieveOffersRequest { ProductPath = "basic-laptop" }
    /// );
    /// </code></example>
    public WithRawResponseTask<GetAllOffersforProductByOfferTypeSuccessResponse> RetrieveAsync(
        RetrieveOffersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<GetAllOffersforProductByOfferTypeSuccessResponse>(
            RetrieveAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Creates product offers or updates existing product offers.
    ///
    /// You can configure product offers to enhance the customer shopping experience by suggesting complementary or alternative products.
    /// </summary>
    /// <example><code>
    /// await client.Products.Offers.CreateOrUpdateAsync(
    ///     new CreateorupdateProductOffersRequest
    ///     {
    ///         ProductPath = "premium-laptop",
    ///         Products = new List&lt;CreateorupdateProductOffersRequestProductsItem&gt;()
    ///         {
    ///             new CreateorupdateProductOffersRequestProductsItem
    ///             {
    ///                 Product = "premium-keyboard",
    ///                 Offers = new List&lt;CreateorupdateProductOffersRequestProductsItemOffersItem&gt;()
    ///                 {
    ///                     new CreateorupdateProductOffersRequestProductsItemOffersItem
    ///                     {
    ///                         Type =
    ///                             CreateorupdateProductOffersRequestProductsItemOffersItemType.CrossSell,
    ///                         Display =
    ///                             new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
    ///                             {
    ///                                 En =
    ///                                     "Discover our complementary products to maximize your results.",
    ///                             },
    ///                         Items = new List&lt;string&gt;() { "wireless-mouse", "keyboard-cover" },
    ///                     },
    ///                     new CreateorupdateProductOffersRequestProductsItemOffersItem
    ///                     {
    ///                         Type = CreateorupdateProductOffersRequestProductsItemOffersItemType.Addon,
    ///                         Display =
    ///                             new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
    ///                             {
    ///                                 En = "Enhance your experience with additional features.",
    ///                             },
    ///                         Items = new List&lt;string&gt;() { "extra-storage" },
    ///                     },
    ///                     new CreateorupdateProductOffersRequestProductsItemOffersItem
    ///                     {
    ///                         Type = CreateorupdateProductOffersRequestProductsItemOffersItemType.Upsell,
    ///                         Display =
    ///                             new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
    ///                             {
    ///                                 En = "Upgrade to the premium version for more features.",
    ///                             },
    ///                         Items = new List&lt;string&gt;() { "premium-laptop" },
    ///                     },
    ///                     new CreateorupdateProductOffersRequestProductsItemOffersItem
    ///                     {
    ///                         Type =
    ///                             CreateorupdateProductOffersRequestProductsItemOffersItemType.Downsell,
    ///                         Display =
    ///                             new CreateorupdateProductOffersRequestProductsItemOffersItemDisplay
    ///                             {
    ///                                 En = "Switch to a more affordable version of the product.",
    ///                             },
    ///                         Items = new List&lt;string&gt;() { "basic-laptop" },
    ///                     },
    ///                 },
    ///             },
    ///         },
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<ProductOffersResponses> CreateOrUpdateAsync(
        CreateorupdateProductOffersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<ProductOffersResponses>(
            CreateOrUpdateAsyncCore(request, options, cancellationToken)
        );
    }
}

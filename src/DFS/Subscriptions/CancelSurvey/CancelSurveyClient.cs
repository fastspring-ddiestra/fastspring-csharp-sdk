using DFS;
using DFS.Core;
using DFS.Subscriptions.CancelSurvey;
using global::System.Text.Json;
using OneOf;

namespace DFS.Subscriptions;

public partial class CancelSurveyClient : ICancelSurveyClient
{
    private readonly RawClient _client;

    internal CancelSurveyClient(RawClient client)
    {
        _client = client;
        Response = new ResponseClient(_client);
    }

    public IResponseClient Response { get; }

    private async Task<
        WithRawResponse<OneOf<CancelSurveyReasonsResponse, CancelSurveyRecordedResponse>>
    > RetrieveAsyncCore(
        RetrieveCancelSurveyRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new DFS.Core.QueryStringBuilder.Builder(capacity: 1)
            .Add("lang", request.Lang)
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
                        "subscriptions/cancelSurvey/reasons/{0}",
                        ValueConvert.ToPathParameterString(request.SubscriptionId)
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
                var responseData = JsonUtils.Deserialize<
                    OneOf<CancelSurveyReasonsResponse, CancelSurveyRecordedResponse>
                >(responseBody)!;
                return new WithRawResponse<
                    OneOf<CancelSurveyReasonsResponse, CancelSurveyRecordedResponse>
                >()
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
    /// Retrieves the cancel survey state for a specific `subscriptionId`.
    /// - If the subscription is **active**, returns the full list of cancel reasons for display.
    ///
    /// - If the subscription is **already canceled**, returns the selected reason, feedback, and language used during cancellation.
    /// </summary>
    /// <example><code>
    /// await client.Subscriptions.CancelSurvey.RetrieveAsync(
    ///     new RetrieveCancelSurveyRequest { SubscriptionId = "1abc2DE_FGhIjKLm3NoPQR" }
    /// );
    /// </code></example>
    public WithRawResponseTask<
        OneOf<CancelSurveyReasonsResponse, CancelSurveyRecordedResponse>
    > RetrieveAsync(
        RetrieveCancelSurveyRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<
            OneOf<CancelSurveyReasonsResponse, CancelSurveyRecordedResponse>
        >(RetrieveAsyncCore(request, options, cancellationToken));
    }
}

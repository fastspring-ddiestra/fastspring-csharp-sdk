using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;

namespace DFS;

/// <summary>
/// Response schema for listing subscriptions.
///
/// The `subscriptions` array has two possible shapes depending on whether
/// query parameters were supplied on the request:
///
/// - **No query params** — `subscriptions` is an array of subscription
///   ID strings. Pagination fields (`page`, `limit`, `total`) are absent.
/// - **With one or more filters** (`accountId`, `status`, `event`,
///   `products`, `scope`, `begin`/`end`, `page`, `limit`) — each item is a
///   full subscription object (same shape as `GetASubscriptionResponse`),
///   and the pagination fields are populated.
///
/// Consumers should inspect each `subscriptions[i]` element at runtime
/// and branch on whether it is a string or an object.
/// </summary>
[Serializable]
public record GetAllSubscriptionsInstancesResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The action performed by the API call.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// The result of the API request (e.g., success or error).
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; set; }

    /// <summary>
    /// Current page number. Only returned when the request included query parameters.
    /// </summary>
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    /// <summary>
    /// Maximum number of results per page. Only returned when the request included query parameters.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    /// <summary>
    /// The next page number of results, or `null` if no additional pages are available.
    /// </summary>
    [JsonPropertyName("nextPage")]
    public int? NextPage { get; set; }

    /// <summary>
    /// Total number of subscriptions matching the filter. Only returned when the request included query parameters.
    /// </summary>
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    /// <summary>
    /// Either a list of subscription ID strings (when the call was made
    /// with no query parameters) or a list of full subscription objects
    /// (when the call was made with one or more filter parameters).
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<OneOf<string, GetASubscriptionResponse>>? Subscriptions { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

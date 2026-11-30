using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Schema for an error response when a subscription-related action fails.
/// </summary>
[Serializable]
public record RetrieveSubscriptionErrorResponse400 : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The API action performed.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// The unique identifier for the subscription.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    /// <summary>
    /// The outcome of the API request. Will be 'error' for an error response.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; set; }

    /// <summary>
    /// Details of the error.
    /// </summary>
    [JsonPropertyName("error")]
    public RetrieveSubscriptionErrorResponse400Error? Error { get; set; }

    /// <summary>
    /// An array of related subscription responses, including individual results and errors.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<RetrieveSubscriptionErrorResponse400SubscriptionsItem>? Subscriptions { get; set; }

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

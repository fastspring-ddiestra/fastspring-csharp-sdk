using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Response containing available cancel reasons for an active subscription.
/// </summary>
[Serializable]
public record CancelSurveyReasonsResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Language code used for localized reason fields.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Site identifier for the subscription.
    /// </summary>
    [JsonPropertyName("site")]
    public string? Site { get; set; }

    /// <summary>
    /// Subscription and product metadata.
    /// </summary>
    [JsonPropertyName("subscription")]
    public CancelSurveyReasonsResponseSubscription? Subscription { get; set; }

    /// <summary>
    /// List of cancel reasons configured for this subscription.
    /// </summary>
    [JsonPropertyName("reasons")]
    public IEnumerable<CancelReason> Reasons { get; set; } = new List<CancelReason>();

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

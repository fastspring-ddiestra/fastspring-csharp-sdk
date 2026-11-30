using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Response schema for reactivating a trial subscription.
/// </summary>
[Serializable]
public record ConvertExpiredTrialWithoutPaymentMethodResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the reactivation session.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The currency used for the subscription.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Timestamp (in milliseconds) when the session expires.
    /// </summary>
    [JsonPropertyName("expires")]
    public long? Expires { get; set; }

    /// <summary>
    /// Unique identifier for the order, if any.
    /// </summary>
    [JsonPropertyName("order")]
    public string? Order { get; set; }

    /// <summary>
    /// Unique identifier for the buyer's account.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// Subtotal amount for the subscription.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public float? Subtotal { get; set; }

    /// <summary>
    /// List of items associated with the subscription.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<ConvertExpiredTrialWithoutPaymentMethodResponseItemsItem>? Items { get; set; }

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

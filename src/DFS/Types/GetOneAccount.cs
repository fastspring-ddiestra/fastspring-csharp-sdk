using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// An account. `action` and `result` are only returned by Retrieve an account, not for the account objects in List all accounts.
/// </summary>
[Serializable]
public record GetOneAccount : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The unique account identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The unique account identifier.
    /// </summary>
    [JsonPropertyName("account")]
    public required string Account { get; set; }

    /// <summary>
    /// The action performed by the API call.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    [JsonPropertyName("contact")]
    public GetOneAccountContact? Contact { get; set; }

    [JsonPropertyName("address")]
    public GetOneAccountAddress? Address { get; set; }

    /// <summary>
    /// Two-letter language code (<see href="https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes">ISO 639</see>).
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Two-letter country code (<see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO 3166-1 alpha-2</see>).
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    [JsonPropertyName("lookup")]
    public GetOneAccountLookup? Lookup { get; set; }

    /// <summary>
    /// FastSpring account URL.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("payment")]
    public GetOneAccountPayment? Payment { get; set; }

    /// <summary>
    /// Array of orders placed by the associated account ID. Each order is represented by a unique order ID.
    /// </summary>
    [JsonPropertyName("orders")]
    public IEnumerable<string>? Orders { get; set; }

    /// <summary>
    /// Array of subscriptions added by the associated account ID. Each subscription is represented by a unique subscription ID.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<string>? Subscriptions { get; set; }

    [JsonPropertyName("charges")]
    public IEnumerable<RetrieveCharges>? Charges { get; set; }

    /// <summary>
    /// A boolean indicating whether an account includes a subscription or not.
    /// </summary>
    [JsonPropertyName("subscribed")]
    public bool? Subscribed { get; set; }

    /// <summary>
    /// Indicates that the request has succeeded or failed.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; set; }

    /// <summary>
    /// Tax exemption details, optional.
    /// </summary>
    [JsonPropertyName("taxExemptionData")]
    public string? TaxExemptionData { get; set; }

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

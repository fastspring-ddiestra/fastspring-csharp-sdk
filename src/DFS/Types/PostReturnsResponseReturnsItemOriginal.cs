using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Original order details associated with the return.
/// </summary>
[Serializable]
public record PostReturnsResponseReturnsItemOriginal : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the original order.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Order identifier.
    /// </summary>
    [JsonPropertyName("order")]
    public string? Order { get; set; }

    /// <summary>
    /// Reference code for the original order.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; set; }

    /// <summary>
    /// Account identifier associated with the original order.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// Currency of the original order amount.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Currency in which the payout was made for the original order.
    /// </summary>
    [JsonPropertyName("payoutCurrency")]
    public string? PayoutCurrency { get; set; }

    /// <summary>
    /// Total amount of the original order.
    /// </summary>
    [JsonPropertyName("total")]
    public double? Total { get; set; }

    /// <summary>
    /// Formatted display of the total amount of the original order.
    /// </summary>
    [JsonPropertyName("totalDisplay")]
    public string? TotalDisplay { get; set; }

    /// <summary>
    /// Total amount in payout currency of the original order.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrency")]
    public double? TotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the total amount in payout currency of the original order.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrencyDisplay")]
    public string? TotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Tax amount on the original order.
    /// </summary>
    [JsonPropertyName("tax")]
    public double? Tax { get; set; }

    /// <summary>
    /// Formatted display of the tax amount on the original order.
    /// </summary>
    [JsonPropertyName("taxDisplay")]
    public string? TaxDisplay { get; set; }

    /// <summary>
    /// Tax amount in payout currency for the original order.
    /// </summary>
    [JsonPropertyName("taxInPayoutCurrency")]
    public double? TaxInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the tax amount in payout currency for the original order.
    /// </summary>
    [JsonPropertyName("taxInPayoutCurrencyDisplay")]
    public string? TaxInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Subtotal amount of the original order.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public double? Subtotal { get; set; }

    /// <summary>
    /// Formatted display of the subtotal amount of the original order.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Subtotal amount in payout currency of the original order.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrency")]
    public double? SubtotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the subtotal amount in payout currency of the original order.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrencyDisplay")]
    public string? SubtotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// List of notes associated with the original order.
    /// </summary>
    [JsonPropertyName("notes")]
    public IEnumerable<string>? Notes { get; set; }

    /// <summary>
    /// Tags associated with the original order.
    /// </summary>
    [JsonPropertyName("tags")]
    public Dictionary<string, string>? Tags { get; set; }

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

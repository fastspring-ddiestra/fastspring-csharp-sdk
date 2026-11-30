using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record RetrieveCharges : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Three-letter currency code (<see href="https://en.wikipedia.org/wiki/ISO_4217">ISO 4217</see>).
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Total after discounts and taxes.
    /// </summary>
    [JsonPropertyName("total")]
    public double? Total { get; set; }

    /// <summary>
    /// Three-letter currency code (<see href="https://en.wikipedia.org/wiki/ISO_4217">ISO 4217</see>).
    /// </summary>
    [JsonPropertyName("payoutCurrency")]
    public string? PayoutCurrency { get; set; }

    /// <summary>
    /// Total after discounts and taxes.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrency")]
    public double? TotalInPayoutCurrency { get; set; }

    /// <summary>
    /// The status of the charge.
    /// </summary>
    [JsonPropertyName("status")]
    public RetrieveChargesStatus? Status { get; set; }

    /// <summary>
    /// The order ID associated with this charge.
    /// </summary>
    [JsonPropertyName("order")]
    public string? Order { get; set; }

    /// <summary>
    /// The order reference associated with this charge.
    /// </summary>
    [JsonPropertyName("orderReference")]
    public string? OrderReference { get; set; }

    /// <summary>
    /// The subscription ID associated with this charge.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    /// <summary>
    /// The timestamp when this charge happened (Unix).
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long? Timestamp { get; set; }

    /// <summary>
    /// The timestamp when this charge happened (Unix).
    /// </summary>
    [JsonPropertyName("timestampValue")]
    public long? TimestampValue { get; set; }

    /// <summary>
    /// The timestamp when this charge happened (Unix seconds).
    /// </summary>
    [JsonPropertyName("timestampInSeconds")]
    public long? TimestampInSeconds { get; set; }

    /// <summary>
    /// The timestamp when this charge happened (MM/DD/YY).
    /// </summary>
    [JsonPropertyName("timestampDisplay")]
    public string? TimestampDisplay { get; set; }

    /// <summary>
    /// The timestamp when this charge happened (<see href="https://www.iso.org/iso-8601-date-and-time-format.html">ISO 8601</see>).
    /// </summary>
    [JsonPropertyName("timestampDisplayISO8601")]
    public DateOnly? TimestampDisplayIso8601 { get; set; }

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

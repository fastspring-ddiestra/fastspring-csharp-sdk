using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details of the amount due for the proration.
/// </summary>
[Serializable]
public record EstimateSubscriptionSuccessResponseAmountDue : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Subtotal amount for the proration.
    /// </summary>
    [JsonPropertyName("prorationSubtotal")]
    public float? ProrationSubtotal { get; set; }

    /// <summary>
    /// Human-readable format of the proration subtotal.
    /// </summary>
    [JsonPropertyName("prorationSubtotalDisplay")]
    public string? ProrationSubtotalDisplay { get; set; }

    /// <summary>
    /// Tax amount for the proration.
    /// </summary>
    [JsonPropertyName("prorationTax")]
    public float? ProrationTax { get; set; }

    /// <summary>
    /// Human-readable format of the proration tax.
    /// </summary>
    [JsonPropertyName("prorationTaxDisplay")]
    public string? ProrationTaxDisplay { get; set; }

    /// <summary>
    /// Total amount due for the proration.
    /// </summary>
    [JsonPropertyName("totalAmountDue")]
    public float? TotalAmountDue { get; set; }

    /// <summary>
    /// Human-readable format of the total amount due.
    /// </summary>
    [JsonPropertyName("totalAmountDueDisplay")]
    public string? TotalAmountDueDisplay { get; set; }

    /// <summary>
    /// Date of the next charge in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("nextChargeDate")]
    public long? NextChargeDate { get; set; }

    /// <summary>
    /// Human-readable format of the next charge date.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplay")]
    public string? NextChargeDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 format of the next charge date.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplayISO8601")]
    public string? NextChargeDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Amount of the next charge.
    /// </summary>
    [JsonPropertyName("nextChargeAmount")]
    public float? NextChargeAmount { get; set; }

    /// <summary>
    /// Human-readable format of the next charge amount.
    /// </summary>
    [JsonPropertyName("nextChargeAmountDisplay")]
    public string? NextChargeAmountDisplay { get; set; }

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

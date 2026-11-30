using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details of the amount due.
/// </summary>
[Serializable]
public record ProformaInvoiceResponseItemsAmountDue : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Proration subtotal amount.
    /// </summary>
    [JsonPropertyName("prorationSubtotal")]
    public double? ProrationSubtotal { get; set; }

    /// <summary>
    /// Proration subtotal display amount.
    /// </summary>
    [JsonPropertyName("prorationSubtotalDisplay")]
    public string? ProrationSubtotalDisplay { get; set; }

    /// <summary>
    /// Proration tax amount.
    /// </summary>
    [JsonPropertyName("prorationTax")]
    public double? ProrationTax { get; set; }

    /// <summary>
    /// Proration tax display amount.
    /// </summary>
    [JsonPropertyName("prorationTaxDisplay")]
    public string? ProrationTaxDisplay { get; set; }

    /// <summary>
    /// Total amount due.
    /// </summary>
    [JsonPropertyName("totalAmountDue")]
    public double? TotalAmountDue { get; set; }

    /// <summary>
    /// Total amount due display.
    /// </summary>
    [JsonPropertyName("totalAmountDueDisplay")]
    public string? TotalAmountDueDisplay { get; set; }

    /// <summary>
    /// Next charge date in epoch milliseconds.
    /// </summary>
    [JsonPropertyName("nextChargeDate")]
    public long? NextChargeDate { get; set; }

    /// <summary>
    /// Next charge date in human-readable format.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplay")]
    public string? NextChargeDateDisplay { get; set; }

    /// <summary>
    /// Next charge date in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplayISO8601")]
    public string? NextChargeDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Next charge amount.
    /// </summary>
    [JsonPropertyName("nextChargeAmount")]
    public double? NextChargeAmount { get; set; }

    /// <summary>
    /// Next charge amount display.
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

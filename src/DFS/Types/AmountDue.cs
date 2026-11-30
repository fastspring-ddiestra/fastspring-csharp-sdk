using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Summary of amounts due.
/// </summary>
[Serializable]
public record AmountDue : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Subtotal of proration amounts.
    /// </summary>
    [JsonPropertyName("prorationSubtotal")]
    public double? ProrationSubtotal { get; set; }

    /// <summary>
    /// Formatted proration subtotal.
    /// </summary>
    [JsonPropertyName("prorationSubtotalDisplay")]
    public string? ProrationSubtotalDisplay { get; set; }

    /// <summary>
    /// Tax on proration amounts.
    /// </summary>
    [JsonPropertyName("prorationTax")]
    public double? ProrationTax { get; set; }

    /// <summary>
    /// Formatted proration tax.
    /// </summary>
    [JsonPropertyName("prorationTaxDisplay")]
    public string? ProrationTaxDisplay { get; set; }

    /// <summary>
    /// Total amount due now.
    /// </summary>
    [JsonPropertyName("totalAmountDue")]
    public double? TotalAmountDue { get; set; }

    /// <summary>
    /// Formatted total amount due.
    /// </summary>
    [JsonPropertyName("totalAmountDueDisplay")]
    public string? TotalAmountDueDisplay { get; set; }

    /// <summary>
    /// Timestamp of the next charge.
    /// </summary>
    [JsonPropertyName("nextChargeDate")]
    public long? NextChargeDate { get; set; }

    /// <summary>
    /// Display string for next charge date.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplay")]
    public string? NextChargeDateDisplay { get; set; }

    /// <summary>
    /// ISO8601 string for next charge date.
    /// </summary>
    [JsonPropertyName("nextChargeDateDisplayISO8601")]
    public string? NextChargeDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Amount of the next charge.
    /// </summary>
    [JsonPropertyName("nextChargeAmount")]
    public double? NextChargeAmount { get; set; }

    /// <summary>
    /// Formatted amount of the next charge.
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

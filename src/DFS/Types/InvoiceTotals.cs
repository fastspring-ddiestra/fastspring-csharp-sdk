using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Final calculated totals for the invoice.
/// </summary>
[Serializable]
public record InvoiceTotals : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Formatted string showing final total.
    /// </summary>
    [JsonPropertyName("payableTotalDisplay")]
    public string? PayableTotalDisplay { get; set; }

    /// <summary>
    /// Formatted string showing subtotal.
    /// </summary>
    [JsonPropertyName("subTotalDisplay")]
    public string? SubTotalDisplay { get; set; }

    /// <summary>
    /// Formatted string showing total discounts.
    /// </summary>
    [JsonPropertyName("discountTotalDisplay")]
    public string? DiscountTotalDisplay { get; set; }

    /// <summary>
    /// Formatted string showing total tax.
    /// </summary>
    [JsonPropertyName("taxTotalDisplay")]
    public string? TaxTotalDisplay { get; set; }

    /// <summary>
    /// Formatted string showing shipping total.
    /// </summary>
    [JsonPropertyName("shippingTotalDisplay")]
    public string? ShippingTotalDisplay { get; set; }

    /// <summary>
    /// Reason for tax exemption if applicable.
    /// </summary>
    [JsonPropertyName("taxExemptionReason")]
    public string? TaxExemptionReason { get; set; }

    /// <summary>
    /// Final amount due.
    /// </summary>
    [JsonPropertyName("payableTotal")]
    public double? PayableTotal { get; set; }

    /// <summary>
    /// Subtotal amount before taxes and discounts.
    /// </summary>
    [JsonPropertyName("subTotal")]
    public double? SubTotal { get; set; }

    /// <summary>
    /// Total discounts applied.
    /// </summary>
    [JsonPropertyName("discountTotal")]
    public double? DiscountTotal { get; set; }

    /// <summary>
    /// Total tax amount.
    /// </summary>
    [JsonPropertyName("taxTotal")]
    public double? TaxTotal { get; set; }

    /// <summary>
    /// Total fees added.
    /// </summary>
    [JsonPropertyName("feesTotal")]
    public double? FeesTotal { get; set; }

    /// <summary>
    /// Shipping cost.
    /// </summary>
    [JsonPropertyName("shippingTotal")]
    public double? ShippingTotal { get; set; }

    /// <summary>
    /// Income total from this invoice.
    /// </summary>
    [JsonPropertyName("incomeTotal")]
    public double? IncomeTotal { get; set; }

    /// <summary>
    /// Fees deducted before payout.
    /// </summary>
    [JsonPropertyName("payoutFeesTotal")]
    public double? PayoutFeesTotal { get; set; }

    /// <summary>
    /// Taxes deducted before payout.
    /// </summary>
    [JsonPropertyName("payoutTaxTotal")]
    public double? PayoutTaxTotal { get; set; }

    /// <summary>
    /// Final payout total.
    /// </summary>
    [JsonPropertyName("payoutTotal")]
    public double? PayoutTotal { get; set; }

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

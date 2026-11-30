using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ProformaInvoiceResponseItemsProposedPlanAddonsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Display name of the add-on.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// Product code of the add-on.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Price of the add-on.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// Price display of the add-on.
    /// </summary>
    [JsonPropertyName("priceDisplay")]
    public string? PriceDisplay { get; set; }

    /// <summary>
    /// Discount on the add-on.
    /// </summary>
    [JsonPropertyName("discount")]
    public double? Discount { get; set; }

    /// <summary>
    /// Discount display of the add-on.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// List of discounts applied to the add-on.
    /// </summary>
    [JsonPropertyName("discounts")]
    public IEnumerable<DiscountAddOn>? Discounts { get; set; }

    /// <summary>
    /// Quantity of the add-on.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Subtotal amount of the add-on.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public double? Subtotal { get; set; }

    /// <summary>
    /// Subtotal display amount of the add-on.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Tax amount of the add-on.
    /// </summary>
    [JsonPropertyName("tax")]
    public double? Tax { get; set; }

    /// <summary>
    /// Tax display amount of the add-on.
    /// </summary>
    [JsonPropertyName("taxDisplay")]
    public string? TaxDisplay { get; set; }

    /// <summary>
    /// Total amount of the add-on.
    /// </summary>
    [JsonPropertyName("total")]
    public double? Total { get; set; }

    /// <summary>
    /// Total display amount of the add-on.
    /// </summary>
    [JsonPropertyName("totalDisplay")]
    public string? TotalDisplay { get; set; }

    /// <summary>
    /// Tax percentage of the add-on.
    /// </summary>
    [JsonPropertyName("taxPercent")]
    public double? TaxPercent { get; set; }

    /// <summary>
    /// Tax percentage display of the add-on.
    /// </summary>
    [JsonPropertyName("taxPercentDisplay")]
    public string? TaxPercentDisplay { get; set; }

    /// <summary>
    /// Prorated item charge amount.
    /// </summary>
    [JsonPropertyName("proratedItemCharge")]
    public double? ProratedItemCharge { get; set; }

    /// <summary>
    /// Prorated item charge display amount.
    /// </summary>
    [JsonPropertyName("proratedItemChargeDisplay")]
    public string? ProratedItemChargeDisplay { get; set; }

    /// <summary>
    /// Prorated item credit amount.
    /// </summary>
    [JsonPropertyName("proratedItemCredit")]
    public double? ProratedItemCredit { get; set; }

    /// <summary>
    /// Prorated item credit display amount.
    /// </summary>
    [JsonPropertyName("proratedItemCreditDisplay")]
    public string? ProratedItemCreditDisplay { get; set; }

    /// <summary>
    /// Prorated item subtotal amount.
    /// </summary>
    [JsonPropertyName("proratedItemSubtotal")]
    public double? ProratedItemSubtotal { get; set; }

    /// <summary>
    /// Prorated item subtotal display amount.
    /// </summary>
    [JsonPropertyName("proratedItemSubtotalDisplay")]
    public string? ProratedItemSubtotalDisplay { get; set; }

    /// <summary>
    /// Prorated item tax amount.
    /// </summary>
    [JsonPropertyName("proratedItemTax")]
    public double? ProratedItemTax { get; set; }

    /// <summary>
    /// Prorated item tax display amount.
    /// </summary>
    [JsonPropertyName("proratedItemTaxDisplay")]
    public string? ProratedItemTaxDisplay { get; set; }

    /// <summary>
    /// Prorated item total amount.
    /// </summary>
    [JsonPropertyName("proratedItemTotal")]
    public double? ProratedItemTotal { get; set; }

    /// <summary>
    /// Prorated item total display amount.
    /// </summary>
    [JsonPropertyName("proratedItemTotalDisplay")]
    public string? ProratedItemTotalDisplay { get; set; }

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

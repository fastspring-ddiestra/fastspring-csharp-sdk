using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record GetOrdersByIdItemsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the product.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Quantity of the product ordered.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Display name of the product.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// Stock keeping unit (SKU) identifier if available.
    /// </summary>
    [JsonPropertyName("sku")]
    public string? Sku { get; set; }

    /// <summary>
    /// URL link to the product image.
    /// </summary>
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Abbreviated or short display name for the product.
    /// </summary>
    [JsonPropertyName("shortDisplay")]
    public string? ShortDisplay { get; set; }

    /// <summary>
    /// Subtotal amount for this product in the base currency.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public double? Subtotal { get; set; }

    /// <summary>
    /// Formatted display for subtotal.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Subtotal amount in payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrency")]
    public double? SubtotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display for subtotal in payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrencyDisplay")]
    public string? SubtotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Discount amount for the product in base currency.
    /// </summary>
    [JsonPropertyName("discount")]
    public double? Discount { get; set; }

    /// <summary>
    /// Formatted display for the discount amount.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// Discount amount in payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrency")]
    public double? DiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display for the discount amount in payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrencyDisplay")]
    public string? DiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Indicates if the item is an add-on product.
    /// </summary>
    [JsonPropertyName("isAddon")]
    public bool? IsAddon { get; set; }

    /// <summary>
    /// Details about the fulfillment of the item. Properties vary by fulfillment type (e.g. license keys, file downloads).
    /// </summary>
    [JsonPropertyName("fulfillments")]
    public Dictionary<string, object?>? Fulfillments { get; set; }

    /// <summary>
    /// Driver information for cross-sell or upsell features.
    /// </summary>
    [JsonPropertyName("driver")]
    public GetOrdersByIdItemsItemDriver? Driver { get; set; }

    /// <summary>
    /// Details on withholdings applicable to the item.
    /// </summary>
    [JsonPropertyName("withholdings")]
    public GetOrdersByIdItemsItemWithholdings? Withholdings { get; set; }

    /// <summary>
    /// Prorated change amount for the item in base currency.
    /// </summary>
    [JsonPropertyName("proratedItemChangeAmount")]
    public double? ProratedItemChangeAmount { get; set; }

    /// <summary>
    /// Formatted display for prorated change amount.
    /// </summary>
    [JsonPropertyName("proratedItemChangeAmountDisplay")]
    public string? ProratedItemChangeAmountDisplay { get; set; }

    /// <summary>
    /// Prorated change amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemChangeAmountInPayoutCurrency")]
    public double? ProratedItemChangeAmountInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display for prorated change amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemChangeAmountInPayoutCurrencyDisplay")]
    public string? ProratedItemChangeAmountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Prorated charge amount in base currency.
    /// </summary>
    [JsonPropertyName("proratedItemProratedCharge")]
    public double? ProratedItemProratedCharge { get; set; }

    /// <summary>
    /// Formatted display for prorated charge amount.
    /// </summary>
    [JsonPropertyName("proratedItemProratedChargeDisplay")]
    public string? ProratedItemProratedChargeDisplay { get; set; }

    /// <summary>
    /// Prorated charge amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemProratedChargeInPayoutCurrency")]
    public double? ProratedItemProratedChargeInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display for prorated charge amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemProratedChargeInPayoutCurrencyDisplay")]
    public string? ProratedItemProratedChargeInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Prorated credit amount in base currency.
    /// </summary>
    [JsonPropertyName("proratedItemCreditAmount")]
    public double? ProratedItemCreditAmount { get; set; }

    /// <summary>
    /// Formatted display for prorated credit amount.
    /// </summary>
    [JsonPropertyName("proratedItemCreditAmountDisplay")]
    public string? ProratedItemCreditAmountDisplay { get; set; }

    /// <summary>
    /// Prorated credit amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemCreditAmountInPayoutCurrency")]
    public double? ProratedItemCreditAmountInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display for prorated credit amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemCreditAmountInPayoutCurrencyDisplay")]
    public string? ProratedItemCreditAmountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Prorated tax amount in base currency.
    /// </summary>
    [JsonPropertyName("proratedItemTaxAmount")]
    public double? ProratedItemTaxAmount { get; set; }

    /// <summary>
    /// Formatted display for prorated tax amount.
    /// </summary>
    [JsonPropertyName("proratedItemTaxAmountDisplay")]
    public string? ProratedItemTaxAmountDisplay { get; set; }

    /// <summary>
    /// Prorated tax amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemTaxAmountInPayoutCurrency")]
    public double? ProratedItemTaxAmountInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display for prorated tax amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemTaxAmountInPayoutCurrencyDisplay")]
    public string? ProratedItemTaxAmountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total prorated amount in base currency.
    /// </summary>
    [JsonPropertyName("proratedItemTotal")]
    public double? ProratedItemTotal { get; set; }

    /// <summary>
    /// Formatted display for prorated total amount.
    /// </summary>
    [JsonPropertyName("proratedItemTotalDisplay")]
    public string? ProratedItemTotalDisplay { get; set; }

    /// <summary>
    /// Total prorated amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemTotalInPayoutCurrency")]
    public double? ProratedItemTotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display for prorated total amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemTotalInPayoutCurrencyDisplay")]
    public string? ProratedItemTotalInPayoutCurrencyDisplay { get; set; }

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

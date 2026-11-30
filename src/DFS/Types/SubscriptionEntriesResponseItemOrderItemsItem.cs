using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record SubscriptionEntriesResponseItemOrderItemsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Product identifier for the item.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Quantity of the product in the order.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Display name of the product.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// Stock Keeping Unit (SKU) of the product.
    /// </summary>
    [JsonPropertyName("sku")]
    public string? Sku { get; set; }

    /// <summary>
    /// URL for the product image.
    /// </summary>
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Shortened display name of the product.
    /// </summary>
    [JsonPropertyName("shortDisplay")]
    public string? ShortDisplay { get; set; }

    /// <summary>
    /// Subtotal price for the product.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public float? Subtotal { get; set; }

    /// <summary>
    /// Subtotal price displayed in currency format.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Subtotal in payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrency")]
    public float? SubtotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Subtotal in payout currency format.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrencyDisplay")]
    public string? SubtotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Additional attributes of the product.
    /// </summary>
    [JsonPropertyName("attributes")]
    public SubscriptionEntriesResponseItemOrderItemsItemAttributes? Attributes { get; set; }

    /// <summary>
    /// Discount applied to the item.
    /// </summary>
    [JsonPropertyName("discount")]
    public float? Discount { get; set; }

    /// <summary>
    /// Display format of the discount.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// Discount amount in payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrency")]
    public float? DiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Display of the discount in payout currency format.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrencyDisplay")]
    public string? DiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Indicates if the item is a subscription.
    /// </summary>
    [JsonPropertyName("isSubscription")]
    public bool? IsSubscription { get; set; }

    /// <summary>
    /// Subscription identifier associated with the item.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    /// <summary>
    /// Fulfillment details for the item.
    /// </summary>
    [JsonPropertyName("fulfillments")]
    public SubscriptionEntriesResponseItemOrderItemsItemFulfillments? Fulfillments { get; set; }

    /// <summary>
    /// Withholding details for the item.
    /// </summary>
    [JsonPropertyName("withholdings")]
    public SubscriptionEntriesResponseItemOrderItemsItemWithholdings? Withholdings { get; set; }

    /// <summary>
    /// Prorated change amount for the item.
    /// </summary>
    [JsonPropertyName("proratedItemChangeAmount")]
    public float? ProratedItemChangeAmount { get; set; }

    /// <summary>
    /// Prorated change amount display format.
    /// </summary>
    [JsonPropertyName("proratedItemChangeAmountDisplay")]
    public string? ProratedItemChangeAmountDisplay { get; set; }

    /// <summary>
    /// Prorated change amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemChangeAmountInPayoutCurrency")]
    public float? ProratedItemChangeAmountInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of the prorated change amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemChangeAmountInPayoutCurrencyDisplay")]
    public string? ProratedItemChangeAmountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total prorated charge for the item.
    /// </summary>
    [JsonPropertyName("proratedItemProratedCharge")]
    public float? ProratedItemProratedCharge { get; set; }

    /// <summary>
    /// Prorated charge display format.
    /// </summary>
    [JsonPropertyName("proratedItemProratedChargeDisplay")]
    public string? ProratedItemProratedChargeDisplay { get; set; }

    /// <summary>
    /// Prorated charge in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemProratedChargeInPayoutCurrency")]
    public float? ProratedItemProratedChargeInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of prorated charge in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemProratedChargeInPayoutCurrencyDisplay")]
    public string? ProratedItemProratedChargeInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total credit amount for the item.
    /// </summary>
    [JsonPropertyName("proratedItemCreditAmount")]
    public float? ProratedItemCreditAmount { get; set; }

    /// <summary>
    /// Display format of the total credit amount.
    /// </summary>
    [JsonPropertyName("proratedItemCreditAmountDisplay")]
    public string? ProratedItemCreditAmountDisplay { get; set; }

    /// <summary>
    /// Credit amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemCreditAmountInPayoutCurrency")]
    public float? ProratedItemCreditAmountInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of the credit amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemCreditAmountInPayoutCurrencyDisplay")]
    public string? ProratedItemCreditAmountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Tax amount for the prorated item.
    /// </summary>
    [JsonPropertyName("proratedItemTaxAmount")]
    public float? ProratedItemTaxAmount { get; set; }

    /// <summary>
    /// Tax amount display format.
    /// </summary>
    [JsonPropertyName("proratedItemTaxAmountDisplay")]
    public string? ProratedItemTaxAmountDisplay { get; set; }

    /// <summary>
    /// Tax amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemTaxAmountInPayoutCurrency")]
    public float? ProratedItemTaxAmountInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of tax amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemTaxAmountInPayoutCurrencyDisplay")]
    public string? ProratedItemTaxAmountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total prorated amount for the item.
    /// </summary>
    [JsonPropertyName("proratedItemTotal")]
    public float? ProratedItemTotal { get; set; }

    /// <summary>
    /// Total prorated amount display format.
    /// </summary>
    [JsonPropertyName("proratedItemTotalDisplay")]
    public string? ProratedItemTotalDisplay { get; set; }

    /// <summary>
    /// Total prorated amount in payout currency.
    /// </summary>
    [JsonPropertyName("proratedItemTotalInPayoutCurrency")]
    public float? ProratedItemTotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Display format of the prorated total in payout currency.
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

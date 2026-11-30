using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Response schema containing detailed subscription information.
/// </summary>
[Serializable]
public record GetASubscriptionResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Identifier for the subscription, same as `id`.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    /// <summary>
    /// Indicates if the subscription is active.
    /// </summary>
    [JsonPropertyName("active")]
    public bool? Active { get; set; }

    /// <summary>
    /// Current state of the subscription (e.g., trial, active, canceled).
    /// </summary>
    [JsonPropertyName("state")]
    public string? State { get; set; }

    /// <summary>
    /// Indicates if the buyer can pause the subscription.
    /// </summary>
    [JsonPropertyName("isSubscriptionEligibleForPauseByBuyer")]
    public bool? IsSubscriptionEligibleForPauseByBuyer { get; set; }

    /// <summary>
    /// Indicates if a pause is scheduled for the subscription.
    /// </summary>
    [JsonPropertyName("isPauseScheduled")]
    public bool? IsPauseScheduled { get; set; }

    /// <summary>
    /// Timestamp of the last change to the subscription in milliseconds.
    /// </summary>
    [JsonPropertyName("changed")]
    public long? Changed { get; set; }

    /// <summary>
    /// Value of the last change timestamp in milliseconds.
    /// </summary>
    [JsonPropertyName("changedValue")]
    public long? ChangedValue { get; set; }

    /// <summary>
    /// Value of the last change timestamp in seconds.
    /// </summary>
    [JsonPropertyName("changedInSeconds")]
    public long? ChangedInSeconds { get; set; }

    /// <summary>
    /// Human-readable display of the last change date.
    /// </summary>
    [JsonPropertyName("changedDisplay")]
    public string? ChangedDisplay { get; set; }

    /// <summary>
    /// Indicates if the subscription is live or in test mode.
    /// </summary>
    [JsonPropertyName("live")]
    public bool? Live { get; set; }

    /// <summary>
    /// Reason for payment decline, if applicable.
    /// </summary>
    [JsonPropertyName("declineReason")]
    public string? DeclineReason { get; set; }

    /// <summary>
    /// The payment method associated with the subscription.
    /// </summary>
    [JsonPropertyName("paymentMethod")]
    public string? PaymentMethod { get; set; }

    /// <summary>
    /// Expiry date of the payment method in MM/YY format.
    /// </summary>
    [JsonPropertyName("expiry")]
    public string? Expiry { get; set; }

    /// <summary>
    /// Last four digits of the payment card.
    /// </summary>
    [JsonPropertyName("cardEnding")]
    public string? CardEnding { get; set; }

    /// <summary>
    /// Type of payment card used (e.g., VISA, Mastercard).
    /// </summary>
    [JsonPropertyName("cardType")]
    public string? CardType { get; set; }

    /// <summary>
    /// Currency used for subscription billing.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Account ID associated with the subscription.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// Product path of the subscription.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// SKU of the subscription product.
    /// </summary>
    [JsonPropertyName("sku")]
    public string? Sku { get; set; }

    /// <summary>
    /// Display name of the subscription product.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// Quantity of the subscription product.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Indicates if the subscription is ad-hoc.
    /// </summary>
    [JsonPropertyName("adhoc")]
    public bool? Adhoc { get; set; }

    /// <summary>
    /// Indicates if the subscription is set to auto-renew.
    /// </summary>
    [JsonPropertyName("autoRenew")]
    public bool? AutoRenew { get; set; }

    /// <summary>
    /// Price of the subscription.
    /// </summary>
    [JsonPropertyName("price")]
    public double? Price { get; set; }

    /// <summary>
    /// Human-readable display of the subscription price.
    /// </summary>
    [JsonPropertyName("priceDisplay")]
    public string? PriceDisplay { get; set; }

    /// <summary>
    /// Subscription price in the payout currency.
    /// </summary>
    [JsonPropertyName("priceInPayoutCurrency")]
    public double? PriceInPayoutCurrency { get; set; }

    /// <summary>
    /// Human-readable display of the subscription price in payout currency.
    /// </summary>
    [JsonPropertyName("priceInPayoutCurrencyDisplay")]
    public string? PriceInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Discount amount applied to the subscription.
    /// </summary>
    [JsonPropertyName("discount")]
    public double? Discount { get; set; }

    /// <summary>
    /// Human-readable display of the discount amount.
    /// </summary>
    [JsonPropertyName("discountDisplay")]
    public string? DiscountDisplay { get; set; }

    /// <summary>
    /// Discount amount in the payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrency")]
    public double? DiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Human-readable display of the discount in payout currency.
    /// </summary>
    [JsonPropertyName("discountInPayoutCurrencyDisplay")]
    public string? DiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Subtotal amount of the subscription.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public double? Subtotal { get; set; }

    /// <summary>
    /// Human-readable display of the subscription subtotal.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Subtotal amount in the payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrency")]
    public double? SubtotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Human-readable display of the subtotal in payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrencyDisplay")]
    public string? SubtotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Custom attributes associated with the subscription.
    /// </summary>
    [JsonPropertyName("attributes")]
    public Dictionary<string, string>? Attributes { get; set; }

    /// <summary>
    /// Add-ons associated with the subscription.
    /// </summary>
    [JsonPropertyName("addons")]
    public IEnumerable<GetASubscriptionResponseAddonsItem>? Addons { get; set; }

    /// <summary>
    /// The next charge date for the subscription (epoch time in milliseconds), or `null` when no further charge is scheduled.
    /// </summary>
    [JsonPropertyName("nextChargeDate")]
    public long? NextChargeDate { get; set; }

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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;

namespace DFS;

/// <summary>
/// Pricing details for the product.
/// </summary>
[Serializable]
public record CreateoneormorenewproductsRequestProductsItemPricing : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The price for the product in different currencies.
    /// </summary>
    [JsonPropertyName("price")]
    public required CreateoneormorenewproductsRequestProductsItemPricingPrice Price { get; set; }

    /// <summary>
    /// The trial period for the product, in days. Only needed if you are creating a subscription.
    /// </summary>
    [JsonPropertyName("trial")]
    public int? Trial { get; set; }

    /// <summary>
    /// The billing interval for the product.
    /// </summary>
    [JsonPropertyName("interval")]
    public CreateoneormorenewproductsRequestProductsItemPricingInterval? Interval { get; set; }

    /// <summary>
    /// Length of the billing interval.
    /// </summary>
    [JsonPropertyName("intervalLength")]
    public int? IntervalLength { get; set; }

    /// <summary>
    /// Defines the behavior for the quantity of the product, such as whether it's allowed to be purchased in different quantities.
    /// </summary>
    [JsonPropertyName("quantityBehavior")]
    public CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior? QuantityBehavior { get; set; }

    /// <summary>
    /// The default quantity for the product, such as 1 if no other quantity is specified.
    /// </summary>
    [JsonPropertyName("quantityDefault")]
    public int? QuantityDefault { get; set; }

    /// <summary>
    /// Whether the payment for the product is collected upfront. This field is optional and defaults to `true` if not specified.
    /// </summary>
    [JsonPropertyName("paymentCollected")]
    public bool? PaymentCollected { get; set; }

    /// <summary>
    /// Whether the trial is paid. This field is optional and defaults to `false` if not specified.
    /// </summary>
    [JsonPropertyName("paidTrial")]
    public bool? PaidTrial { get; set; }

    /// <summary>
    /// The price for the trial period in different currencies. This is mandatory if `paidTrial` is true.
    /// </summary>
    [JsonPropertyName("trialPrice")]
    public CreateoneormorenewproductsRequestProductsItemPricingTrialPrice? TrialPrice { get; set; }

    /// <summary>
    /// Defines the discount applied when a minimum order quantity is reached, either as a percentage off or a fixed amount off.
    ///
    /// | Input Format                                 | Description                                                                                                                                | Example                             |
    /// |----------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------|-------------------------------------|
    /// | `&lt;quantity&gt;: &lt;discount&gt;`                     | Percentage discount. If `&lt;quantity&gt;` units are purchased, a `&lt;discount&gt;`% discount is applied.                                             | `10: 25`                            |
    /// | `&lt;quantity&gt;: {&lt;currency&gt;: &lt;amount&gt;, ...}`    | Fixed amount discount. If `&lt;quantity&gt;` units are purchased, the discount is a fixed `&lt;amount&gt;` off in the specified currency.               | `10: {USD: 25.00, EUR: 15}`          |
    ///
    /// **Note:** Mixed discount types (combining percentage and fixed amounts for the same quantity) are not supported.
    /// </summary>
    [JsonPropertyName("quantityDiscounts")]
    public Dictionary<
        string,
        OneOf<double, Dictionary<string, double>>
    >? QuantityDiscounts { get; set; }

    /// <summary>
    /// Reason for the discount in various languages.
    /// </summary>
    [JsonPropertyName("discountReason")]
    public CreateoneormorenewproductsRequestProductsItemPricingDiscountReason? DiscountReason { get; set; }

    /// <summary>
    /// Duration (in billing intervals) for which the discount applies.
    /// </summary>
    [JsonPropertyName("discountDuration")]
    public int? DiscountDuration { get; set; }

    /// <summary>
    /// Reminder notification settings.
    /// </summary>
    [JsonPropertyName("reminderNotification")]
    public CreateoneormorenewproductsRequestProductsItemPricingReminderNotification? ReminderNotification { get; set; }

    /// <summary>
    /// Overdue notification settings.
    /// </summary>
    [JsonPropertyName("overdueNotification")]
    public CreateoneormorenewproductsRequestProductsItemPricingOverdueNotification? OverdueNotification { get; set; }

    /// <summary>
    /// Cancellation details for the product pricing.
    /// </summary>
    [JsonPropertyName("cancellation")]
    public CreateoneormorenewproductsRequestProductsItemPricingCancellation? Cancellation { get; set; }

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

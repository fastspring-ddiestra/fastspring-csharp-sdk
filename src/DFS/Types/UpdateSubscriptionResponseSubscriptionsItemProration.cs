using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details of proration calculations, if applicable.
/// </summary>
[Serializable]
public record UpdateSubscriptionResponseSubscriptionsItemProration : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The product path for the subscription item.
    /// </summary>
    [JsonPropertyName("productPath")]
    public string? ProductPath { get; set; }

    /// <summary>
    /// The currency used for the proration calculations.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// The start date of the next billing period.
    /// </summary>
    [JsonPropertyName("nextPeriodStartDate")]
    public DateTime? NextPeriodStartDate { get; set; }

    /// <summary>
    /// The end date of the next billing period.
    /// </summary>
    [JsonPropertyName("nextPeriodEndDate")]
    public DateTime? NextPeriodEndDate { get; set; }

    /// <summary>
    /// The remaining days in the previous billing period before the change.
    /// </summary>
    [JsonPropertyName("previousRemainingDays")]
    public double? PreviousRemainingDays { get; set; }

    /// <summary>
    /// The days elapsed in the current billing period.
    /// </summary>
    [JsonPropertyName("periodPastDays")]
    public double? PeriodPastDays { get; set; }

    /// <summary>
    /// The remaining days in the new billing period after the change.
    /// </summary>
    [JsonPropertyName("nextRemainingDays")]
    public double? NextRemainingDays { get; set; }

    /// <summary>
    /// Details about the regular billing period.
    /// </summary>
    [JsonPropertyName("regularPeriod")]
    public UpdateSubscriptionResponseSubscriptionsItemProrationRegularPeriod? RegularPeriod { get; set; }

    /// <summary>
    /// Pricing details for the next billing period.
    /// </summary>
    [JsonPropertyName("nextPricePerPeriod")]
    public UpdateSubscriptionResponseSubscriptionsItemProrationNextPricePerPeriod? NextPricePerPeriod { get; set; }

    /// <summary>
    /// Pricing details for the previous billing period.
    /// </summary>
    [JsonPropertyName("previousPricePerPeriod")]
    public UpdateSubscriptionResponseSubscriptionsItemProrationPreviousPricePerPeriod? PreviousPricePerPeriod { get; set; }

    /// <summary>
    /// The prorated amount for the used portion of the subscription.
    /// </summary>
    [JsonPropertyName("utilizedAmount")]
    public double? UtilizedAmount { get; set; }

    /// <summary>
    /// The credit amount applied for unused portions.
    /// </summary>
    [JsonPropertyName("creditAmount")]
    public double? CreditAmount { get; set; }

    /// <summary>
    /// The prorated price for the new item.
    /// </summary>
    [JsonPropertyName("proratedAmount")]
    public double? ProratedAmount { get; set; }

    /// <summary>
    /// The charge applied after proration.
    /// </summary>
    [JsonPropertyName("chargeAmount")]
    public double? ChargeAmount { get; set; }

    /// <summary>
    /// The prorated price for the unused portion of the subscription.
    /// </summary>
    [JsonPropertyName("prorateAdjustment")]
    public double? ProrateAdjustment { get; set; }

    /// <summary>
    /// The refunded amount for unused portions.
    /// </summary>
    [JsonPropertyName("refundAmount")]
    public double? RefundAmount { get; set; }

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

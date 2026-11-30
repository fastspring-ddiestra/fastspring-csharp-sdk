using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record ResumeSubscriptionResponseInstructionsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Identifier for the product associated with the instruction.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Type of the instruction (e.g., regular, discounted).
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// Indicates whether the instruction is not for a trial period.
    /// </summary>
    [JsonPropertyName("isNotTrial")]
    public bool? IsNotTrial { get; set; }

    /// <summary>
    /// Timestamp of the period start date in milliseconds.
    /// </summary>
    [JsonPropertyName("periodStartDate")]
    public long? PeriodStartDate { get; set; }

    /// <summary>
    /// Value of the period start date in milliseconds.
    /// </summary>
    [JsonPropertyName("periodStartDateValue")]
    public long? PeriodStartDateValue { get; set; }

    /// <summary>
    /// Period start date in seconds.
    /// </summary>
    [JsonPropertyName("periodStartDateInSeconds")]
    public long? PeriodStartDateInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the period start date.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplay")]
    public string? PeriodStartDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted period start date.
    /// </summary>
    [JsonPropertyName("periodStartDateDisplayISO8601")]
    public DateOnly? PeriodStartDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Timestamp of the period end date in milliseconds. Can be null if not applicable.
    /// </summary>
    [JsonPropertyName("periodEndDate")]
    public long? PeriodEndDate { get; set; }

    /// <summary>
    /// Value of the period end date in milliseconds. Can be null if not applicable.
    /// </summary>
    [JsonPropertyName("periodEndDateValue")]
    public long? PeriodEndDateValue { get; set; }

    /// <summary>
    /// Period end date in seconds. Can be null if not applicable.
    /// </summary>
    [JsonPropertyName("periodEndDateInSeconds")]
    public long? PeriodEndDateInSeconds { get; set; }

    /// <summary>
    /// Formatted display of the period end date. Can be null if not applicable.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplay")]
    public string? PeriodEndDateDisplay { get; set; }

    /// <summary>
    /// ISO 8601 formatted period end date. Can be null if not applicable.
    /// </summary>
    [JsonPropertyName("periodEndDateDisplayISO8601")]
    public DateOnly? PeriodEndDateDisplayIso8601 { get; set; }

    /// <summary>
    /// Unit of the subscription interval (e.g., year, month).
    /// </summary>
    [JsonPropertyName("intervalUnit")]
    public string? IntervalUnit { get; set; }

    /// <summary>
    /// Length of the subscription interval.
    /// </summary>
    [JsonPropertyName("intervalLength")]
    public int? IntervalLength { get; set; }

    /// <summary>
    /// Discount percentage applied during the period.
    /// </summary>
    [JsonPropertyName("discountPercent")]
    public float? DiscountPercent { get; set; }

    /// <summary>
    /// Value of the discount percentage.
    /// </summary>
    [JsonPropertyName("discountPercentValue")]
    public float? DiscountPercentValue { get; set; }

    /// <summary>
    /// Formatted display of the discount percentage.
    /// </summary>
    [JsonPropertyName("discountPercentDisplay")]
    public string? DiscountPercentDisplay { get; set; }

    /// <summary>
    /// Total discount amount during the period.
    /// </summary>
    [JsonPropertyName("discountTotal")]
    public float? DiscountTotal { get; set; }

    /// <summary>
    /// Formatted display of the total discount amount.
    /// </summary>
    [JsonPropertyName("discountTotalDisplay")]
    public string? DiscountTotalDisplay { get; set; }

    /// <summary>
    /// Total discount amount in payout currency during the period.
    /// </summary>
    [JsonPropertyName("discountTotalInPayoutCurrency")]
    public float? DiscountTotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the total discount amount in payout currency.
    /// </summary>
    [JsonPropertyName("discountTotalInPayoutCurrencyDisplay")]
    public string? DiscountTotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Discount per unit during the period.
    /// </summary>
    [JsonPropertyName("unitDiscount")]
    public float? UnitDiscount { get; set; }

    /// <summary>
    /// Formatted display of the discount per unit.
    /// </summary>
    [JsonPropertyName("unitDiscountDisplay")]
    public string? UnitDiscountDisplay { get; set; }

    /// <summary>
    /// Discount per unit in payout currency during the period.
    /// </summary>
    [JsonPropertyName("unitDiscountInPayoutCurrency")]
    public float? UnitDiscountInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the discount per unit in payout currency.
    /// </summary>
    [JsonPropertyName("unitDiscountInPayoutCurrencyDisplay")]
    public string? UnitDiscountInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Price per unit during the period.
    /// </summary>
    [JsonPropertyName("price")]
    public float? Price { get; set; }

    /// <summary>
    /// Formatted display of the price per unit.
    /// </summary>
    [JsonPropertyName("priceDisplay")]
    public string? PriceDisplay { get; set; }

    /// <summary>
    /// Price per unit in payout currency during the period.
    /// </summary>
    [JsonPropertyName("priceInPayoutCurrency")]
    public float? PriceInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the price per unit in payout currency.
    /// </summary>
    [JsonPropertyName("priceInPayoutCurrencyDisplay")]
    public string? PriceInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total price during the period.
    /// </summary>
    [JsonPropertyName("priceTotal")]
    public float? PriceTotal { get; set; }

    /// <summary>
    /// Formatted display of the total price.
    /// </summary>
    [JsonPropertyName("priceTotalDisplay")]
    public string? PriceTotalDisplay { get; set; }

    /// <summary>
    /// Total price in payout currency during the period.
    /// </summary>
    [JsonPropertyName("priceTotalInPayoutCurrency")]
    public float? PriceTotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the total price in payout currency.
    /// </summary>
    [JsonPropertyName("priceTotalInPayoutCurrencyDisplay")]
    public string? PriceTotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Price per unit during the period.
    /// </summary>
    [JsonPropertyName("unitPrice")]
    public float? UnitPrice { get; set; }

    /// <summary>
    /// Formatted display of the price per unit.
    /// </summary>
    [JsonPropertyName("unitPriceDisplay")]
    public string? UnitPriceDisplay { get; set; }

    /// <summary>
    /// Price per unit in payout currency during the period.
    /// </summary>
    [JsonPropertyName("unitPriceInPayoutCurrency")]
    public float? UnitPriceInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the price per unit in payout currency.
    /// </summary>
    [JsonPropertyName("unitPriceInPayoutCurrencyDisplay")]
    public string? UnitPriceInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total amount for the period.
    /// </summary>
    [JsonPropertyName("total")]
    public float? Total { get; set; }

    /// <summary>
    /// Formatted display of the total amount.
    /// </summary>
    [JsonPropertyName("totalDisplay")]
    public string? TotalDisplay { get; set; }

    /// <summary>
    /// Total amount in payout currency during the period.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrency")]
    public float? TotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the total amount in payout currency.
    /// </summary>
    [JsonPropertyName("totalInPayoutCurrencyDisplay")]
    public string? TotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total amount including taxes for the period.
    /// </summary>
    [JsonPropertyName("totalWithTaxes")]
    public float? TotalWithTaxes { get; set; }

    /// <summary>
    /// Formatted display of the total amount including taxes.
    /// </summary>
    [JsonPropertyName("totalWithTaxesDisplay")]
    public string? TotalWithTaxesDisplay { get; set; }

    /// <summary>
    /// Total amount including taxes in payout currency during the period.
    /// </summary>
    [JsonPropertyName("totalWithTaxesInPayoutCurrency")]
    public float? TotalWithTaxesInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the total amount including taxes in payout currency.
    /// </summary>
    [JsonPropertyName("totalWithTaxesInPayoutCurrencyDisplay")]
    public string? TotalWithTaxesInPayoutCurrencyDisplay { get; set; }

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

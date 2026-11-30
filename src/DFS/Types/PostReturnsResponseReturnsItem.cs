using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record PostReturnsResponseReturnsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier to reference a specific return.
    /// </summary>
    [JsonPropertyName("return")]
    public string? Return { get; set; }

    /// <summary>
    /// Quote identifier associated with the return, if any.
    /// </summary>
    [JsonPropertyName("quote")]
    public string? Quote { get; set; }

    /// <summary>
    /// Reference code for the return.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; set; }

    /// <summary>
    /// Indicates whether the return process has been completed.
    /// </summary>
    [JsonPropertyName("completed")]
    public bool? Completed { get; set; }

    /// <summary>
    /// Timestamp indicating when the return was last changed.
    /// </summary>
    [JsonPropertyName("changed")]
    public double? Changed { get; set; }

    /// <summary>
    /// Value representing when the return was changed.
    /// </summary>
    [JsonPropertyName("changedValue")]
    public double? ChangedValue { get; set; }

    /// <summary>
    /// Timestamp in seconds indicating when the return was changed.
    /// </summary>
    [JsonPropertyName("changedInSeconds")]
    public double? ChangedInSeconds { get; set; }

    /// <summary>
    /// Formatted display date for when the return was changed.
    /// </summary>
    [JsonPropertyName("changedDisplay")]
    public string? ChangedDisplay { get; set; }

    /// <summary>
    /// ISO8601 formatted date for when the return was changed.
    /// </summary>
    [JsonPropertyName("changedDisplayISO8601")]
    public DateOnly? ChangedDisplayIso8601 { get; set; }

    /// <summary>
    /// Indicates if the return is live.
    /// </summary>
    [JsonPropertyName("live")]
    public bool? Live { get; set; }

    /// <summary>
    /// Identifier for the account associated with the return.
    /// </summary>
    [JsonPropertyName("account")]
    public string? Account { get; set; }

    /// <summary>
    /// Currency of the return amount.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Currency in which the payout is made.
    /// </summary>
    [JsonPropertyName("payoutCurrency")]
    public string? PayoutCurrency { get; set; }

    /// <summary>
    /// Total return amount.
    /// </summary>
    [JsonPropertyName("totalReturn")]
    public double? TotalReturn { get; set; }

    /// <summary>
    /// Formatted display of the total return amount.
    /// </summary>
    [JsonPropertyName("totalReturnDisplay")]
    public string? TotalReturnDisplay { get; set; }

    /// <summary>
    /// Total return amount in payout currency.
    /// </summary>
    [JsonPropertyName("totalReturnInPayoutCurrency")]
    public double? TotalReturnInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the total return amount in payout currency.
    /// </summary>
    [JsonPropertyName("totalReturnInPayoutCurrencyDisplay")]
    public string? TotalReturnInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Tax amount on the return.
    /// </summary>
    [JsonPropertyName("tax")]
    public double? Tax { get; set; }

    /// <summary>
    /// Formatted display of the tax amount on the return.
    /// </summary>
    [JsonPropertyName("taxDisplay")]
    public string? TaxDisplay { get; set; }

    /// <summary>
    /// Tax amount in payout currency.
    /// </summary>
    [JsonPropertyName("taxInPayoutCurrency")]
    public double? TaxInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the tax amount in payout currency.
    /// </summary>
    [JsonPropertyName("taxInPayoutCurrencyDisplay")]
    public string? TaxInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Subtotal amount of the return.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public double? Subtotal { get; set; }

    /// <summary>
    /// Formatted display of the subtotal amount.
    /// </summary>
    [JsonPropertyName("subtotalDisplay")]
    public string? SubtotalDisplay { get; set; }

    /// <summary>
    /// Subtotal amount in payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrency")]
    public double? SubtotalInPayoutCurrency { get; set; }

    /// <summary>
    /// Formatted display of the subtotal amount in payout currency.
    /// </summary>
    [JsonPropertyName("subtotalInPayoutCurrencyDisplay")]
    public string? SubtotalInPayoutCurrencyDisplay { get; set; }

    /// <summary>
    /// Total refund amount in payout currency.
    /// </summary>
    [JsonPropertyName("totalRefundInPayoutCurrency")]
    public double? TotalRefundInPayoutCurrency { get; set; }

    /// <summary>
    /// Payment details associated with the return.
    /// </summary>
    [JsonPropertyName("payment")]
    public PostReturnsResponseReturnsItemPayment? Payment { get; set; }

    /// <summary>
    /// Reason for the return.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    /// <summary>
    /// Additional notes regarding the return.
    /// </summary>
    [JsonPropertyName("note")]
    public string? Note { get; set; }

    /// <summary>
    /// Type of the return.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// Type of performer handling the refund.
    /// </summary>
    [JsonPropertyName("refundPerformerType")]
    public string? RefundPerformerType { get; set; }

    /// <summary>
    /// Source component of the refund.
    /// </summary>
    [JsonPropertyName("refundSourceComponent")]
    public string? RefundSourceComponent { get; set; }

    /// <summary>
    /// Original order details associated with the return.
    /// </summary>
    [JsonPropertyName("original")]
    public PostReturnsResponseReturnsItemOriginal? Original { get; set; }

    /// <summary>
    /// Customer details associated with the return.
    /// </summary>
    [JsonPropertyName("customer")]
    public PostReturnsResponseReturnsItemCustomer? Customer { get; set; }

    [JsonPropertyName("items")]
    public IEnumerable<PostReturnsResponseReturnsItemItemsItem>? Items { get; set; }

    /// <summary>
    /// Identifier of the performer handling the refund.
    /// </summary>
    [JsonPropertyName("refundPerformer")]
    public string? RefundPerformer { get; set; }

    /// <summary>
    /// Action taken for the refund.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// Result of the refund action.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; set; }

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

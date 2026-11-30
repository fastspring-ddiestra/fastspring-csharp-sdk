using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record PostSubscriptionSyncResponseReportItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Cumulative Annual Run Rate until the endDate selected.
    /// </summary>
    [JsonPropertyName("arr")]
    public double? Arr { get; set; }

    /// <summary>
    /// Cumulative number of subscriptions until the endDate selected.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public double? Subscriptions { get; set; }

    /// <summary>
    /// Subscribers lost in the selected period of time.
    /// </summary>
    [JsonPropertyName("subscriber_loss")]
    public double? SubscriberLoss { get; set; }

    /// <summary>
    /// Sum of subscriber loss over the prior 30 days divided by the active customers 30 days ago.
    /// </summary>
    [JsonPropertyName("customer_churn")]
    public double? CustomerChurn { get; set; }

    /// <summary>
    /// Cumulative number of subscribers until the endDate selected.
    /// </summary>
    [JsonPropertyName("subscribers")]
    public double? Subscribers { get; set; }

    /// <summary>
    /// (MRR for the current day - MRR 30 days ago)/ MRR 30 days ago.
    /// </summary>
    [JsonPropertyName("mrr_growth_rate")]
    public double? MrrGrowthRate { get; set; }

    /// <summary>
    /// New subscribers in the selected period of time.
    /// </summary>
    [JsonPropertyName("new_subscribers")]
    public double? NewSubscribers { get; set; }

    /// <summary>
    /// Cumulative Average Monthly Recurring Revenue until the endDate selected.
    /// </summary>
    [JsonPropertyName("average_mrr")]
    public double? AverageMrr { get; set; }

    /// <summary>
    /// Cumulative Monthly Recurring Revenue until the endDate selected.
    /// </summary>
    [JsonPropertyName("mrr")]
    public double? Mrr { get; set; }

    /// <summary>
    /// The product name.
    /// </summary>
    [JsonPropertyName("product_name")]
    public string? ProductName { get; set; }

    /// <summary>
    /// Date of the subscription.
    /// </summary>
    [JsonPropertyName("occurred_date")]
    public DateOnly? OccurredDate { get; set; }

    /// <summary>
    /// Number of cancellations in the selected period of time.
    /// </summary>
    [JsonPropertyName("cancellations")]
    public int? Cancellations { get; set; }

    /// <summary>
    /// Sum of MRR decrease over the prior 30 days divided by the MRR 30 days ago.
    /// </summary>
    [JsonPropertyName("revenue_churn")]
    public double? RevenueChurn { get; set; }

    /// <summary>
    /// The AVG MRR divided by the customer churn (percentage).
    /// </summary>
    [JsonPropertyName("lifetime_value")]
    public double? LifetimeValue { get; set; }

    /// <summary>
    /// MRR decrease in the selected period.
    /// </summary>
    [JsonPropertyName("mrr_decrease")]
    public double? MrrDecrease { get; set; }

    /// <summary>
    /// MRR increase in the selected period.
    /// </summary>
    [JsonPropertyName("mrr_increase")]
    public double? MrrIncrease { get; set; }

    /// <summary>
    /// An identifier for the store or site associated with the quote/report.
    /// </summary>
    [JsonPropertyName("site_id")]
    public string? SiteId { get; set; }

    /// <summary>
    /// The country name.
    /// </summary>
    [JsonPropertyName("country_name")]
    public string? CountryName { get; set; }

    /// <summary>
    /// Number of activations in the selected period of time.
    /// </summary>
    [JsonPropertyName("activations")]
    public double? Activations { get; set; }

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

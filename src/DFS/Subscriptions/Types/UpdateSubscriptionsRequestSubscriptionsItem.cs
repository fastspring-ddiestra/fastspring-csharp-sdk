using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record UpdateSubscriptionsRequestSubscriptionsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required string Subscription { get; set; }

    /// <summary>
    /// Catalog product path of the new subscription product.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Quantity of the product or add-on.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// The next charge date for the subscription (UTC format or epoch time in milliseconds).
    /// </summary>
    [JsonPropertyName("next")]
    public DateTime? Next { get; set; }

    /// <summary>
    /// The end date for the subscription (YYYY-MM-DD format) or 0 for indefinite renewal.
    /// </summary>
    [JsonPropertyName("end")]
    public DateOnly? End { get; set; }

    /// <summary>
    /// Indicates whether the end date is explicitly set.
    /// </summary>
    [JsonPropertyName("isEndDateSet")]
    public bool? IsEndDateSet { get; set; }

    /// <summary>
    /// Array of coupon codes applied to the subscription. Pass an empty array to remove coupons.
    /// </summary>
    [JsonPropertyName("coupons")]
    public IEnumerable<string>? Coupons { get; set; }

    /// <summary>
    /// List of add-on products to add, update, or remove for the subscription.
    /// </summary>
    [JsonPropertyName("addons")]
    public IEnumerable<UpdateSubscriptionsRequestSubscriptionsItemAddonsItem>? Addons { get; set; }

    /// <summary>
    /// Pricing and discount details for the subscription.
    /// </summary>
    [JsonPropertyName("pricing")]
    public UpdateSubscriptionsRequestSubscriptionsItemPricing? Pricing { get; set; }

    /// <summary>
    /// If true, changes the subscription to manual renewal.
    /// </summary>
    [JsonPropertyName("manualRenew")]
    public bool? ManualRenew { get; set; }

    /// <summary>
    /// Tax exemption ID to add or update for the subscription.
    /// </summary>
    [JsonPropertyName("taxExemptId")]
    public string? TaxExemptId { get; set; }

    /// <summary>
    /// Set to null to resume a canceled subscription.
    /// </summary>
    [JsonPropertyName("deactivation")]
    public string? Deactivation { get; set; }

    /// <summary>
    /// If true, calculates prorated charges or credits based on changes made. Any refunds are applied as a credit to the remaining period.
    ///
    /// The `prorate` parameter is not supported when updating the next charge date.
    /// </summary>
    [JsonPropertyName("prorate")]
    public bool? Prorate { get; set; }

    /// <summary>
    /// If true, returns a preview of prorated charges and credits without committing the changes.
    /// </summary>
    [JsonPropertyName("preview")]
    public bool? Preview { get; set; }

    /// <summary>
    /// Number of remaining billing periods for the subscription. Set to null for indefinite renewal.
    /// </summary>
    [JsonPropertyName("remainingPeriods")]
    public int? RemainingPeriods { get; set; }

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

using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record EstimateSubscriptionsRequest
{
    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required string Subscription { get; set; }

    /// <summary>
    /// Product identifier for the subscription change.
    /// </summary>
    [JsonPropertyName("product")]
    public string? Product { get; set; }

    /// <summary>
    /// Quantity of the product.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Pricing details for the subscription.
    /// </summary>
    [JsonPropertyName("pricing")]
    public EstimateSubscriptionsRequestPricing? Pricing { get; set; }

    /// <summary>
    /// List of add-ons included in the subscription.
    /// </summary>
    [JsonPropertyName("addons")]
    public IEnumerable<EstimateSubscriptionsRequestAddonsItem>? Addons { get; set; }

    /// <summary>
    /// Indicates whether the subscription change should be prorated.
    /// </summary>
    [JsonPropertyName("prorate")]
    public bool? Prorate { get; set; }

    /// <summary>
    /// Array of coupon codes to be applied to the subscription.
    /// </summary>
    [JsonPropertyName("coupons")]
    public IEnumerable<string>? Coupons { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

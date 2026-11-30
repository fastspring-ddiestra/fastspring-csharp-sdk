using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Polymorphic result. Contains 'status' for execution, or full plan details for preview.
/// </summary>
[Serializable]
public record SubscriptionChangeResult : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The subscription ID.
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; set; }

    /// <summary>
    /// Returned during execution or failure.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>
    /// Error details if the operation failed for this subscription.
    /// </summary>
    [JsonPropertyName("error")]
    public SubscriptionChangeResultError? Error { get; set; }

    [JsonPropertyName("currentPlan")]
    public PlanSnapshot? CurrentPlan { get; set; }

    [JsonPropertyName("proposedPlan")]
    public PlanSnapshot? ProposedPlan { get; set; }

    [JsonPropertyName("amountDue")]
    public AmountDue? AmountDue { get; set; }

    [JsonPropertyName("discountTotals")]
    public DiscountTotals? DiscountTotals { get; set; }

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

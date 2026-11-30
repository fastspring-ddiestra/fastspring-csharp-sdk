using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details of the product that this item renews into.
/// </summary>
[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemItemsItemRenewIntoProductsItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Product ID into which the item renews.
    /// </summary>
    [JsonPropertyName("renewIntoProductId")]
    public string? RenewIntoProductId { get; set; }

    /// <summary>
    /// Path or identifier for the renewing product.
    /// </summary>
    [JsonPropertyName("renewIntoPath")]
    public string? RenewIntoPath { get; set; }

    /// <summary>
    /// Price for the renewing product.
    /// </summary>
    [JsonPropertyName("renewIntoPrice")]
    public float? RenewIntoPrice { get; set; }

    /// <summary>
    /// Period for the renewing product (e.g., Weekly, Monthly).
    /// </summary>
    [JsonPropertyName("renewIntoPeriod")]
    public string? RenewIntoPeriod { get; set; }

    /// <summary>
    /// Level or tier for the renewal.
    /// </summary>
    [JsonPropertyName("renewIntoLevel")]
    public int? RenewIntoLevel { get; set; }

    /// <summary>
    /// Interval count for the renewal (e.g., "2" months).
    /// </summary>
    [JsonPropertyName("renewIntoIntervalCount")]
    public string? RenewIntoIntervalCount { get; set; }

    /// <summary>
    /// Upcoming product name or handle after renewal.
    /// </summary>
    [JsonPropertyName("renewIntoUpcomingProduct")]
    public string? RenewIntoUpcomingProduct { get; set; }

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

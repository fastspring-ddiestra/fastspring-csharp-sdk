using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record SubscriptionHistoryResponseChangesItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The timestamp when the change was inserted.
    /// </summary>
    [JsonPropertyName("insertTimestamp")]
    public long? InsertTimestamp { get; set; }

    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    [JsonPropertyName("subscriptionId")]
    public string? SubscriptionId { get; set; }

    /// <summary>
    /// Unique identifier for the site.
    /// </summary>
    [JsonPropertyName("siteId")]
    public string? SiteId { get; set; }

    /// <summary>
    /// Unique identifier for the change.
    /// </summary>
    [JsonPropertyName("changeId")]
    public string? ChangeId { get; set; }

    /// <summary>
    /// Indicates if the change is prorated.
    /// </summary>
    [JsonPropertyName("prorated")]
    public bool? Prorated { get; set; }

    /// <summary>
    /// Unique identifier for the order associated with the change.
    /// </summary>
    [JsonPropertyName("orderId")]
    public string? OrderId { get; set; }

    /// <summary>
    /// Reference for the order associated with the change.
    /// </summary>
    [JsonPropertyName("orderRef")]
    public string? OrderRef { get; set; }

    /// <summary>
    /// Type of item associated with the change.
    /// </summary>
    [JsonPropertyName("itemType")]
    public string? ItemType { get; set; }

    /// <summary>
    /// Unique identifier for the item.
    /// </summary>
    [JsonPropertyName("itemId")]
    public string? ItemId { get; set; }

    /// <summary>
    /// Path of the product associated with the item.
    /// </summary>
    [JsonPropertyName("itemProductPath")]
    public string? ItemProductPath { get; set; }

    /// <summary>
    /// Display name of the product associated with the item.
    /// </summary>
    [JsonPropertyName("itemProductDisplay")]
    public string? ItemProductDisplay { get; set; }

    /// <summary>
    /// SKU of the product associated with the item.
    /// </summary>
    [JsonPropertyName("itemProductSku")]
    public string? ItemProductSku { get; set; }

    /// <summary>
    /// Type of change made to the subscription.
    /// </summary>
    [JsonPropertyName("changeType")]
    public string? ChangeType { get; set; }

    /// <summary>
    /// Previous state or quantity of the item.
    /// </summary>
    [JsonPropertyName("changedFrom")]
    public string? ChangedFrom { get; set; }

    /// <summary>
    /// Display representation of the previous state or quantity.
    /// </summary>
    [JsonPropertyName("changedFromDisplay")]
    public string? ChangedFromDisplay { get; set; }

    /// <summary>
    /// Updated state or quantity of the item.
    /// </summary>
    [JsonPropertyName("changedTo")]
    public string? ChangedTo { get; set; }

    /// <summary>
    /// Display representation of the updated state or quantity.
    /// </summary>
    [JsonPropertyName("changedToDisplay")]
    public string? ChangedToDisplay { get; set; }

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

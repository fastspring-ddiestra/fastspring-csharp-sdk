using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Details of a single item in the invoice.
/// </summary>
[Serializable]
public record InvoiceItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the invoice item.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// ID of the original transaction item.
    /// </summary>
    [JsonPropertyName("acquisitionTransactionItemId")]
    public string? AcquisitionTransactionItemId { get; set; }

    /// <summary>
    /// Display name of the item.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    /// ID of the parent invoice.
    /// </summary>
    [JsonPropertyName("invoiceId")]
    public string? InvoiceId { get; set; }

    /// <summary>
    /// ID of the parent item, if this is a child item.
    /// </summary>
    [JsonPropertyName("parentId")]
    public string? ParentId { get; set; }

    /// <summary>
    /// Array of any child items (usually empty).
    /// </summary>
    [JsonPropertyName("childItems")]
    public IEnumerable<string>? ChildItems { get; set; }

    /// <summary>
    /// Format of the product (e.g., DIGITAL, PHYSICAL).
    /// </summary>
    [JsonPropertyName("productFormat")]
    public string? ProductFormat { get; set; }

    /// <summary>
    /// Catalog identifier or path for the product.
    /// </summary>
    [JsonPropertyName("productPath")]
    public string? ProductPath { get; set; }

    /// <summary>
    /// Type of product (BASE, ADD-ON, etc).
    /// </summary>
    [JsonPropertyName("productType")]
    public string? ProductType { get; set; }

    /// <summary>
    /// Unit price of the item before tax.
    /// </summary>
    [JsonPropertyName("listPrice")]
    public double? ListPrice { get; set; }

    /// <summary>
    /// Free trial duration, if applicable.
    /// </summary>
    [JsonPropertyName("freeTrialPeriod")]
    public string? FreeTrialPeriod { get; set; }

    /// <summary>
    /// Subscription billing period (e.g., monthly).
    /// </summary>
    [JsonPropertyName("period")]
    public string? Period { get; set; }

    /// <summary>
    /// Number of billing periods.
    /// </summary>
    [JsonPropertyName("periodCount")]
    public int? PeriodCount { get; set; }

    /// <summary>
    /// Date when the billing period ends.
    /// </summary>
    [JsonPropertyName("periodEndDate")]
    public DateTime? PeriodEndDate { get; set; }

    /// <summary>
    /// Price charged for this billing period.
    /// </summary>
    [JsonPropertyName("periodPrice")]
    public double? PeriodPrice { get; set; }

    /// <summary>
    /// Cost of shipping applied to this item.
    /// </summary>
    [JsonPropertyName("shippingPrice")]
    public double? ShippingPrice { get; set; }

    /// <summary>
    /// Item total before shipping and tax.
    /// </summary>
    [JsonPropertyName("totalPreShippingPrice")]
    public double? TotalPreShippingPrice { get; set; }

    /// <summary>
    /// Taxes applied to this item.
    /// </summary>
    [JsonPropertyName("itemTaxes")]
    public IEnumerable<InvoiceItemItemTaxesItem>? ItemTaxes { get; set; }

    /// <summary>
    /// Whether this is a subscription item.
    /// </summary>
    [JsonPropertyName("subscription")]
    public bool? Subscription { get; set; }

    /// <summary>
    /// If this item auto-renews.
    /// </summary>
    [JsonPropertyName("autoRenew")]
    public bool? AutoRenew { get; set; }

    /// <summary>
    /// Whether this item is exempt from tax.
    /// </summary>
    [JsonPropertyName("taxExempt")]
    public bool? TaxExempt { get; set; }

    /// <summary>
    /// Quantity of the product purchased.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    /// <summary>
    /// Position of this item relative to others.
    /// </summary>
    [JsonPropertyName("siblingPosition")]
    public int? SiblingPosition { get; set; }

    /// <summary>
    /// Detailed description of the item.
    /// </summary>
    [JsonPropertyName("extendedItemDescription")]
    public string? ExtendedItemDescription { get; set; }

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

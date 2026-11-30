using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record PostReturnsRequestReturnsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the order being returned or the order reference.
    /// </summary>
    [JsonPropertyName("order")]
    public required string Order { get; set; }

    /// <summary>
    /// Reason code for the return. The `reason` key in the request body accepts the following 10 unique values:
    ///
    /// | **Key**                      | **Reason**                                 |
    /// |------------------------------|--------------------------------------------|
    /// | `TAX_REFUND`                 | Tax return                                 |
    /// | `PRODUCT_NOT_RECEIVED`       | Product not received                       |
    /// | `PRODUCT_DIFFERENCE`         | Product not as expected                    |
    /// | `FRAUD`                      | Fraudulent transaction                     |
    /// | `ORDER_ERROR`                | Incorrect order or order error             |
    /// | `DISCOUNT`                   | Discount or coupon                         |
    /// | `DUPLICATE_ORDER`            | Duplicate order                            |
    /// | `COMPATIBILITY_ISSUE`        | Compatibility issue                        |
    /// | `OTHER`                      | Other reason                               |
    /// | `NONE`                       | None                                       |
    ///
    /// If your payload contains a value that doesn't match those in this table, FastSpring will still create the return but insert `None` as the reason for the return.
    /// </summary>
    [JsonPropertyName("reason")]
    public PostReturnsRequestReturnsItemReason? Reason { get; set; }

    /// <summary>
    /// Optional, customer-visible note explaining the return reason.
    /// </summary>
    [JsonPropertyName("note")]
    public string? Note { get; set; }

    /// <summary>
    /// Notify the customer of the return via email.
    ///
    /// - `ORIGINAL` = Yes, notify the customer.
    /// - `NONE` = No notification.
    /// </summary>
    [JsonPropertyName("notification")]
    public PostReturnsRequestReturnsItemNotification? Notification { get; set; }

    /// <summary>
    /// Type of refund. Defaults to `FULL` if omitted.
    /// </summary>
    [JsonPropertyName("refundType")]
    public PostReturnsRequestReturnsItemRefundType? RefundType { get; set; }

    /// <summary>
    /// List of return items. Ignored when refundType = FULL.
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<PostReturnsRequestReturnsItemItemsItem>? Items { get; set; }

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

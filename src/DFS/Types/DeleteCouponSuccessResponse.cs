using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record DeleteCouponSuccessResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Path identifier of the deleted coupon.
    /// </summary>
    [JsonPropertyName("coupon")]
    public string? Coupon { get; set; }

    /// <summary>
    /// The operation performed. Returned as the literal string `delete coupon` (with a space), not `coupon.delete`.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// Indicates the operation succeeded.
    /// </summary>
    [JsonPropertyName("result")]
    public DeleteCouponSuccessResponseResult? Result { get; set; }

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

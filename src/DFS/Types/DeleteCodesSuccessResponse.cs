using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record DeleteCodesSuccessResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Path identifier of the coupon whose codes were deleted.
    /// </summary>
    [JsonPropertyName("coupon")]
    public string? Coupon { get; set; }

    /// <summary>
    /// The codes that were deleted.
    /// </summary>
    [JsonPropertyName("codes deleted")]
    public IEnumerable<string>? CodesDeleted { get; set; }

    /// <summary>
    /// The operation performed.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// Indicates the operation succeeded.
    /// </summary>
    [JsonPropertyName("result")]
    public DeleteCodesSuccessResponseResult? Result { get; set; }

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

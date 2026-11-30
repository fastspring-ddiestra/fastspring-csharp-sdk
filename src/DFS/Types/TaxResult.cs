using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;

namespace DFS;

/// <summary>
/// Preview output for a single region (country + currency).
/// </summary>
[Serializable]
public record TaxResult : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// ISO 3166-1 alpha-2 country code for this result group.
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>
    /// ISO 4217 currency code used for amounts in this group.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Group-level postal/ZIP code (if provided in the request).
    /// </summary>
    [JsonPropertyName("zip")]
    public string? Zip { get; set; }

    /// <summary>
    /// Number of items evaluated in this group (pre-pagination).
    /// </summary>
    [JsonPropertyName("totalGroupItems")]
    public int? TotalGroupItems { get; set; }

    /// <summary>
    /// One entry per requested item (aligned to the input order within the group).
    /// </summary>
    [JsonPropertyName("items")]
    public IEnumerable<OneOf<TaxResultItemSuccess, TaxResultItemError>>? Items { get; set; }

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

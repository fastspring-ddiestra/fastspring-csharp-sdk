using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record PostRevenueAsyncResponseRequestFilter : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Start date (YYYY-MM-DD) for the reporting range.
    /// </summary>
    [JsonPropertyName("startDate")]
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// End date (YYYY-MM-DD) for the reporting range.
    /// </summary>
    [JsonPropertyName("endDate")]
    public DateOnly? EndDate { get; set; }

    /// <summary>
    /// Last update reference date (YYYY-MM-DD).
    /// </summary>
    [JsonPropertyName("syncDate")]
    public DateOnly? SyncDate { get; set; }

    /// <summary>
    /// List of product names to filter by.
    /// </summary>
    [JsonPropertyName("productNames")]
    public IEnumerable<string>? ProductNames { get; set; }

    /// <summary>
    /// List of product paths to filter the report by.
    /// </summary>
    [JsonPropertyName("productPaths")]
    public IEnumerable<string>? ProductPaths { get; set; }

    /// <summary>
    /// The country code in 2-letter ISO format.
    /// </summary>
    [JsonPropertyName("countryISO")]
    public IEnumerable<string>? CountryIso { get; set; }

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

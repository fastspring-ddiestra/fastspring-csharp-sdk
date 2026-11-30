using DFS;
using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Data;

/// <summary>
/// Filtering criteria for the subscription report, including date ranges, product filters, country codes, and segments.
/// </summary>
[Serializable]
public record GenerateSubscriptionReportRequestFilter : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Start date (YYYY-MM-DD) for the reporting range.
    /// </summary>
    [JsonPropertyName("startDate")]
    public required DateOnly StartDate { get; set; }

    /// <summary>
    /// End date (YYYY-MM-DD) for the reporting range.
    /// </summary>
    [JsonPropertyName("endDate")]
    public required DateOnly EndDate { get; set; }

    /// <summary>
    /// Last update reference date (YYYY-MM-DD).
    /// </summary>
    [JsonPropertyName("syncDate")]
    public DateOnly? SyncDate { get; set; }

    /// <summary>
    /// List of 2-letter country codes to filter the report by.
    /// </summary>
    [JsonPropertyName("countryISO")]
    public IEnumerable<string>? CountryIso { get; set; }

    /// <summary>
    /// List of product names to filter the report by.
    /// </summary>
    [JsonPropertyName("productNames")]
    public IEnumerable<string>? ProductNames { get; set; }

    /// <summary>
    /// List of product paths to filter the report by.
    /// </summary>
    [JsonPropertyName("productPaths")]
    public IEnumerable<string>? ProductPaths { get; set; }

    /// <summary>
    /// List of segment identifiers to filter the report by.
    /// </summary>
    [JsonPropertyName("segments")]
    public IEnumerable<string>? Segments { get; set; }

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

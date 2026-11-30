using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record PostSubscriptionAsyncResponseRequestFilter : IJsonOnDeserialized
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
    /// List of product names to filter the report by.
    /// </summary>
    [JsonPropertyName("productNames")]
    public IEnumerable<string>? ProductNames { get; set; }

    /// <summary>
    /// List of country names to filter the report by.
    /// </summary>
    [JsonPropertyName("countryNames")]
    public IEnumerable<string>? CountryNames { get; set; }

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

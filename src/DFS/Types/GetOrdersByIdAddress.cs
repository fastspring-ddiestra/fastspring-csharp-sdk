using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Address information associated with the order.
/// </summary>
[Serializable]
public record GetOrdersByIdAddress : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// City, district, suburb, town, or village.
    /// </summary>
    [JsonPropertyName("city")]
    public string? City { get; set; }

    /// <summary>
    /// Two-letter ISO code of the US state.
    /// </summary>
    [JsonPropertyName("regionCode")]
    public string? RegionCode { get; set; }

    /// <summary>
    /// State or region, formatted for display.
    /// </summary>
    [JsonPropertyName("regionDisplay")]
    public string? RegionDisplay { get; set; }

    /// <summary>
    /// State or region.
    /// </summary>
    [JsonPropertyName("region")]
    public string? Region { get; set; }

    /// <summary>
    /// ZIP or postal code.
    /// </summary>
    [JsonPropertyName("postalCode")]
    public string? PostalCode { get; set; }

    /// <summary>
    /// Two-letter country code.
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>
    /// String of address information formatted for display.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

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

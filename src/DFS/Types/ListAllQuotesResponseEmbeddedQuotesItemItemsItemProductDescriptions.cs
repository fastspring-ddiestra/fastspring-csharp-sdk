using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// Localized display and summary of the product.
/// </summary>
[Serializable]
public record ListAllQuotesResponseEmbeddedQuotesItemItemsItemProductDescriptions
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Localized display text.
    /// </summary>
    [JsonPropertyName("display")]
    public ListAllQuotesResponseEmbeddedQuotesItemItemsItemProductDescriptionsDisplay? Display { get; set; }

    /// <summary>
    /// Localized summary text.
    /// </summary>
    [JsonPropertyName("summary")]
    public ListAllQuotesResponseEmbeddedQuotesItemItemsItemProductDescriptionsSummary? Summary { get; set; }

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

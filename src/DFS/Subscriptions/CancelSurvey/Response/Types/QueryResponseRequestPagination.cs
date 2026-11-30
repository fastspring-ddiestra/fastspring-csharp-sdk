using DFS;
using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[Serializable]
public record QueryResponseRequestPagination : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Max number of records to return per page.
    /// </summary>
    [JsonPropertyName("limit")]
    public required int Limit { get; set; }

    /// <summary>
    /// Number of records to skip before returning results.
    /// </summary>
    [JsonPropertyName("offset")]
    public required int Offset { get; set; }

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

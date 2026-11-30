using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record PostRevenueSyncResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Total number of rows in the report, across all pages.
    /// </summary>
    [JsonPropertyName("totalRows")]
    public int? TotalRows { get; set; }

    [JsonPropertyName("report")]
    public IEnumerable<PostRevenueSyncResponseReportItem>? Report { get; set; }

    [JsonPropertyName("request")]
    public PostRevenueSyncResponseRequest? Request { get; set; }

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

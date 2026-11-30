using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record PostRevenueAsyncResponseRequest : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("filter")]
    public PostRevenueAsyncResponseRequestFilter? Filter { get; set; }

    /// <summary>
    /// Columns to include in the revenue report.
    /// </summary>
    [JsonPropertyName("reportColumns")]
    public IEnumerable<string>? ReportColumns { get; set; }

    /// <summary>
    /// Fields used to group or aggregate the data.
    /// </summary>
    [JsonPropertyName("groupBy")]
    public IEnumerable<string>? GroupBy { get; set; }

    /// <summary>
    /// Number of records to return per page.
    /// </summary>
    [JsonPropertyName("pageCount")]
    public int? PageCount { get; set; }

    /// <summary>
    /// Specifies the page number of results to be returned.
    /// </summary>
    [JsonPropertyName("pageNumber")]
    public int? PageNumber { get; set; }

    /// <summary>
    /// Indicates if the report generation was requested asynchronously.
    /// </summary>
    [JsonPropertyName("async")]
    public bool? Async { get; set; }

    /// <summary>
    /// List of emails to notify upon job completion.
    /// </summary>
    [JsonPropertyName("notificationEmails")]
    public IEnumerable<string>? NotificationEmails { get; set; }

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

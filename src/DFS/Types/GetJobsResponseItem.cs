using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

/// <summary>
/// A single report-generation job record.
/// </summary>
[Serializable]
public record GetJobsResponseItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for the job.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Current status of the job (e.g., PENDING, PROCESSING, COMPLETE, FAILED).
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>
    /// Name assigned to the job.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Timestamp when the job was created (ISO 8601). The API returns it without a time zone offset (for example `2026-11-17T14:35:19`), so it isn't typed as `date-time`.
    /// </summary>
    [JsonPropertyName("created")]
    public string? Created { get; set; }

    /// <summary>
    /// Timestamp when the job was completed (ISO 8601). The API returns it without a time zone offset (for example `2026-11-17T14:35:22`), so it isn't typed as `date-time`.
    /// </summary>
    [JsonPropertyName("completeDate")]
    public string? CompleteDate { get; set; }

    /// <summary>
    /// URL to download the report once the job is complete.
    /// </summary>
    [JsonPropertyName("downloadUrl")]
    public string? DownloadUrl { get; set; }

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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;

namespace DFS;

[Serializable]
public record GetAllAccounts : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The action performed by the API call.
    /// </summary>
    [JsonPropertyName("action")]
    public string? Action { get; set; }

    /// <summary>
    /// Indicates that the request has succeeded or failed.
    /// </summary>
    [JsonPropertyName("result")]
    public string? Result { get; set; }

    /// <summary>
    /// The page number of results returned.
    /// </summary>
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    /// <summary>
    /// The limit of how many objects were returned per page.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    /// <summary>
    /// The next page number of results returned.
    /// </summary>
    [JsonPropertyName("nextPage")]
    public int? NextPage { get; set; }

    /// <summary>
    /// The total number of accounts returned.
    /// </summary>
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    /// <summary>
    /// Either a list of account ID strings (when the call was made with no filter parameters) or a list of full account objects (when the call was made with a filter such as `email`).
    /// </summary>
    [JsonPropertyName("accounts")]
    public IEnumerable<OneOf<string, GetOneAccount>>? Accounts { get; set; }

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

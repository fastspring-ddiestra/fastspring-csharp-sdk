using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS;

[Serializable]
public record RetrieveInvoicesRequest
{
    /// <summary>
    /// The unique identifier of the invoice to retrieve.
    /// </summary>
    [JsonIgnore]
    public required string InvoiceId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

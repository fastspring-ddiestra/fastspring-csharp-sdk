using DFS.Core;
using global::System.Text.Json.Serialization;

namespace DFS.Products;

[Serializable]
public record RetrievePriceRequest
{
    /// <summary>
    /// Unique identifier to reference a specific product, also known as the product path ID.
    /// </summary>
    [JsonIgnore]
    public required string ProductPath { get; set; }

    /// <summary>
    /// The country for which the product price is being requested. This helps filter pricing based on the country's specific pricing rules or regional offers (e.g., "US", "DE").
    /// </summary>
    [JsonIgnore]
    public string? Country { get; set; }

    /// <summary>
    /// The currency in which the product price should be displayed. This allows the system to return the price in a specific currency (e.g., "USD", "EUR").
    /// </summary>
    [JsonIgnore]
    public string? Currency { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}

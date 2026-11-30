using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[JsonConverter(typeof(QueryResponseRequestSortingOrder.QueryResponseRequestSortingOrderSerializer))]
[Serializable]
public readonly record struct QueryResponseRequestSortingOrder : IStringEnum
{
    public static readonly QueryResponseRequestSortingOrder Asc = new(Values.Asc);

    public static readonly QueryResponseRequestSortingOrder Desc = new(Values.Desc);

    public QueryResponseRequestSortingOrder(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static QueryResponseRequestSortingOrder FromCustom(string value)
    {
        return new QueryResponseRequestSortingOrder(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(QueryResponseRequestSortingOrder value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(QueryResponseRequestSortingOrder value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(QueryResponseRequestSortingOrder value) => value.Value;

    public static explicit operator QueryResponseRequestSortingOrder(string value) => new(value);

    internal class QueryResponseRequestSortingOrderSerializer
        : JsonConverter<QueryResponseRequestSortingOrder>
    {
        public override QueryResponseRequestSortingOrder Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new QueryResponseRequestSortingOrder(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            QueryResponseRequestSortingOrder value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override QueryResponseRequestSortingOrder ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new QueryResponseRequestSortingOrder(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            QueryResponseRequestSortingOrder value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Asc = "asc";

        public const string Desc = "desc";
    }
}

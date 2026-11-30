using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[JsonConverter(typeof(QueryResponseRequestSortingField.QueryResponseRequestSortingFieldSerializer))]
[Serializable]
public readonly record struct QueryResponseRequestSortingField : IStringEnum
{
    public static readonly QueryResponseRequestSortingField CreationTime = new(Values.CreationTime);

    public static readonly QueryResponseRequestSortingField ReasonId = new(Values.ReasonId);

    public QueryResponseRequestSortingField(string value)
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
    public static QueryResponseRequestSortingField FromCustom(string value)
    {
        return new QueryResponseRequestSortingField(value);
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

    public static bool operator ==(QueryResponseRequestSortingField value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(QueryResponseRequestSortingField value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(QueryResponseRequestSortingField value) => value.Value;

    public static explicit operator QueryResponseRequestSortingField(string value) => new(value);

    internal class QueryResponseRequestSortingFieldSerializer
        : JsonConverter<QueryResponseRequestSortingField>
    {
        public override QueryResponseRequestSortingField Read(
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
            return new QueryResponseRequestSortingField(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            QueryResponseRequestSortingField value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override QueryResponseRequestSortingField ReadAsPropertyName(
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
            return new QueryResponseRequestSortingField(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            QueryResponseRequestSortingField value,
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
        public const string CreationTime = "creationTime";

        public const string ReasonId = "reasonId";
    }
}

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(ListHistorySubscriptionsRequestOrder.ListHistorySubscriptionsRequestOrderSerializer)
)]
[Serializable]
public readonly record struct ListHistorySubscriptionsRequestOrder : IStringEnum
{
    public static readonly ListHistorySubscriptionsRequestOrder Increasing = new(Values.Increasing);

    public static readonly ListHistorySubscriptionsRequestOrder Decreasing = new(Values.Decreasing);

    public ListHistorySubscriptionsRequestOrder(string value)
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
    public static ListHistorySubscriptionsRequestOrder FromCustom(string value)
    {
        return new ListHistorySubscriptionsRequestOrder(value);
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

    public static bool operator ==(ListHistorySubscriptionsRequestOrder value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ListHistorySubscriptionsRequestOrder value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ListHistorySubscriptionsRequestOrder value) =>
        value.Value;

    public static explicit operator ListHistorySubscriptionsRequestOrder(string value) =>
        new(value);

    internal class ListHistorySubscriptionsRequestOrderSerializer
        : JsonConverter<ListHistorySubscriptionsRequestOrder>
    {
        public override ListHistorySubscriptionsRequestOrder Read(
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
            return new ListHistorySubscriptionsRequestOrder(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListHistorySubscriptionsRequestOrder value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListHistorySubscriptionsRequestOrder ReadAsPropertyName(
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
            return new ListHistorySubscriptionsRequestOrder(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListHistorySubscriptionsRequestOrder value,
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
        public const string Increasing = "increasing";

        public const string Decreasing = "decreasing";
    }
}

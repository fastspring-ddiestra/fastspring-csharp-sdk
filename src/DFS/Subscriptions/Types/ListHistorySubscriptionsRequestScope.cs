using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(ListHistorySubscriptionsRequestScope.ListHistorySubscriptionsRequestScopeSerializer)
)]
[Serializable]
public readonly record struct ListHistorySubscriptionsRequestScope : IStringEnum
{
    public static readonly ListHistorySubscriptionsRequestScope BasePlan = new(Values.BasePlan);

    public static readonly ListHistorySubscriptionsRequestScope AddOn = new(Values.AddOn);

    public ListHistorySubscriptionsRequestScope(string value)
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
    public static ListHistorySubscriptionsRequestScope FromCustom(string value)
    {
        return new ListHistorySubscriptionsRequestScope(value);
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

    public static bool operator ==(ListHistorySubscriptionsRequestScope value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ListHistorySubscriptionsRequestScope value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ListHistorySubscriptionsRequestScope value) =>
        value.Value;

    public static explicit operator ListHistorySubscriptionsRequestScope(string value) =>
        new(value);

    internal class ListHistorySubscriptionsRequestScopeSerializer
        : JsonConverter<ListHistorySubscriptionsRequestScope>
    {
        public override ListHistorySubscriptionsRequestScope Read(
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
            return new ListHistorySubscriptionsRequestScope(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListHistorySubscriptionsRequestScope value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListHistorySubscriptionsRequestScope ReadAsPropertyName(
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
            return new ListHistorySubscriptionsRequestScope(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListHistorySubscriptionsRequestScope value,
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
        public const string BasePlan = "base_plan";

        public const string AddOn = "add_on";
    }
}

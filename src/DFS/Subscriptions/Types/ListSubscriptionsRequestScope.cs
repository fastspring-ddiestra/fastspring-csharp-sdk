using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(ListSubscriptionsRequestScope.ListSubscriptionsRequestScopeSerializer))]
[Serializable]
public readonly record struct ListSubscriptionsRequestScope : IStringEnum
{
    public static readonly ListSubscriptionsRequestScope All = new(Values.All);

    public static readonly ListSubscriptionsRequestScope Live = new(Values.Live);

    public static readonly ListSubscriptionsRequestScope Test = new(Values.Test);

    public ListSubscriptionsRequestScope(string value)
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
    public static ListSubscriptionsRequestScope FromCustom(string value)
    {
        return new ListSubscriptionsRequestScope(value);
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

    public static bool operator ==(ListSubscriptionsRequestScope value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ListSubscriptionsRequestScope value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ListSubscriptionsRequestScope value) => value.Value;

    public static explicit operator ListSubscriptionsRequestScope(string value) => new(value);

    internal class ListSubscriptionsRequestScopeSerializer
        : JsonConverter<ListSubscriptionsRequestScope>
    {
        public override ListSubscriptionsRequestScope Read(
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
            return new ListSubscriptionsRequestScope(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListSubscriptionsRequestScope value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListSubscriptionsRequestScope ReadAsPropertyName(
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
            return new ListSubscriptionsRequestScope(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListSubscriptionsRequestScope value,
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
        public const string All = "all";

        public const string Live = "live";

        public const string Test = "test";
    }
}

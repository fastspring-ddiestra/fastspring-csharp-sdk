using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(ListAccountsRequestSubscriptions.ListAccountsRequestSubscriptionsSerializer))]
[Serializable]
public readonly record struct ListAccountsRequestSubscriptions : IStringEnum
{
    public static readonly ListAccountsRequestSubscriptions Active = new(Values.Active);

    public static readonly ListAccountsRequestSubscriptions Ended = new(Values.Ended);

    public static readonly ListAccountsRequestSubscriptions Canceled = new(Values.Canceled);

    public static readonly ListAccountsRequestSubscriptions Started = new(Values.Started);

    public ListAccountsRequestSubscriptions(string value)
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
    public static ListAccountsRequestSubscriptions FromCustom(string value)
    {
        return new ListAccountsRequestSubscriptions(value);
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

    public static bool operator ==(ListAccountsRequestSubscriptions value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ListAccountsRequestSubscriptions value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ListAccountsRequestSubscriptions value) => value.Value;

    public static explicit operator ListAccountsRequestSubscriptions(string value) => new(value);

    internal class ListAccountsRequestSubscriptionsSerializer
        : JsonConverter<ListAccountsRequestSubscriptions>
    {
        public override ListAccountsRequestSubscriptions Read(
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
            return new ListAccountsRequestSubscriptions(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListAccountsRequestSubscriptions value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListAccountsRequestSubscriptions ReadAsPropertyName(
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
            return new ListAccountsRequestSubscriptions(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListAccountsRequestSubscriptions value,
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
        public const string Active = "active";

        public const string Ended = "ended";

        public const string Canceled = "canceled";

        public const string Started = "started";
    }
}

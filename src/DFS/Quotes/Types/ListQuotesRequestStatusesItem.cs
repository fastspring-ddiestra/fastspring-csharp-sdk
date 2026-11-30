using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(ListQuotesRequestStatusesItem.ListQuotesRequestStatusesItemSerializer))]
[Serializable]
public readonly record struct ListQuotesRequestStatusesItem : IStringEnum
{
    public static readonly ListQuotesRequestStatusesItem Open = new(Values.Open);

    public static readonly ListQuotesRequestStatusesItem Canceled = new(Values.Canceled);

    public static readonly ListQuotesRequestStatusesItem AwaitingPayment = new(
        Values.AwaitingPayment
    );

    public static readonly ListQuotesRequestStatusesItem Completed = new(Values.Completed);

    public static readonly ListQuotesRequestStatusesItem Expired = new(Values.Expired);

    public ListQuotesRequestStatusesItem(string value)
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
    public static ListQuotesRequestStatusesItem FromCustom(string value)
    {
        return new ListQuotesRequestStatusesItem(value);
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

    public static bool operator ==(ListQuotesRequestStatusesItem value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ListQuotesRequestStatusesItem value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ListQuotesRequestStatusesItem value) => value.Value;

    public static explicit operator ListQuotesRequestStatusesItem(string value) => new(value);

    internal class ListQuotesRequestStatusesItemSerializer
        : JsonConverter<ListQuotesRequestStatusesItem>
    {
        public override ListQuotesRequestStatusesItem Read(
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
            return new ListQuotesRequestStatusesItem(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListQuotesRequestStatusesItem value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListQuotesRequestStatusesItem ReadAsPropertyName(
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
            return new ListQuotesRequestStatusesItem(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListQuotesRequestStatusesItem value,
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
        public const string Open = "OPEN";

        public const string Canceled = "CANCELED";

        public const string AwaitingPayment = "AWAITING_PAYMENT";

        public const string Completed = "COMPLETED";

        public const string Expired = "EXPIRED";
    }
}

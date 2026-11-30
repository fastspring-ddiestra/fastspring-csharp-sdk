using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(ListAllQuotesResponseEmbeddedQuotesItemStatus.ListAllQuotesResponseEmbeddedQuotesItemStatusSerializer)
)]
[Serializable]
public readonly record struct ListAllQuotesResponseEmbeddedQuotesItemStatus : IStringEnum
{
    public static readonly ListAllQuotesResponseEmbeddedQuotesItemStatus Open = new(Values.Open);

    public static readonly ListAllQuotesResponseEmbeddedQuotesItemStatus Canceled = new(
        Values.Canceled
    );

    public static readonly ListAllQuotesResponseEmbeddedQuotesItemStatus AwaitingPayment = new(
        Values.AwaitingPayment
    );

    public static readonly ListAllQuotesResponseEmbeddedQuotesItemStatus Completed = new(
        Values.Completed
    );

    public static readonly ListAllQuotesResponseEmbeddedQuotesItemStatus Expired = new(
        Values.Expired
    );

    public ListAllQuotesResponseEmbeddedQuotesItemStatus(string value)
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
    public static ListAllQuotesResponseEmbeddedQuotesItemStatus FromCustom(string value)
    {
        return new ListAllQuotesResponseEmbeddedQuotesItemStatus(value);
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

    public static bool operator ==(
        ListAllQuotesResponseEmbeddedQuotesItemStatus value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        ListAllQuotesResponseEmbeddedQuotesItemStatus value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(ListAllQuotesResponseEmbeddedQuotesItemStatus value) =>
        value.Value;

    public static explicit operator ListAllQuotesResponseEmbeddedQuotesItemStatus(string value) =>
        new(value);

    internal class ListAllQuotesResponseEmbeddedQuotesItemStatusSerializer
        : JsonConverter<ListAllQuotesResponseEmbeddedQuotesItemStatus>
    {
        public override ListAllQuotesResponseEmbeddedQuotesItemStatus Read(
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
            return new ListAllQuotesResponseEmbeddedQuotesItemStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListAllQuotesResponseEmbeddedQuotesItemStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListAllQuotesResponseEmbeddedQuotesItemStatus ReadAsPropertyName(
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
            return new ListAllQuotesResponseEmbeddedQuotesItemStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListAllQuotesResponseEmbeddedQuotesItemStatus value,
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

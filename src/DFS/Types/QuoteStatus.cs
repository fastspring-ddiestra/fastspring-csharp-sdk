using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(QuoteStatus.QuoteStatusSerializer))]
[Serializable]
public readonly record struct QuoteStatus : IStringEnum
{
    public static readonly QuoteStatus Open = new(Values.Open);

    public static readonly QuoteStatus Canceled = new(Values.Canceled);

    public static readonly QuoteStatus AwaitingPayment = new(Values.AwaitingPayment);

    public static readonly QuoteStatus Completed = new(Values.Completed);

    public static readonly QuoteStatus Expired = new(Values.Expired);

    public QuoteStatus(string value)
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
    public static QuoteStatus FromCustom(string value)
    {
        return new QuoteStatus(value);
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

    public static bool operator ==(QuoteStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(QuoteStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(QuoteStatus value) => value.Value;

    public static explicit operator QuoteStatus(string value) => new(value);

    internal class QuoteStatusSerializer : JsonConverter<QuoteStatus>
    {
        public override QuoteStatus Read(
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
            return new QuoteStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            QuoteStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override QuoteStatus ReadAsPropertyName(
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
            return new QuoteStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            QuoteStatus value,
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

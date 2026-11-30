using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(QuoteFulfillmentTerm.QuoteFulfillmentTermSerializer))]
[Serializable]
public readonly record struct QuoteFulfillmentTerm : IStringEnum
{
    public static readonly QuoteFulfillmentTerm OnPayment = new(Values.OnPayment);

    public static readonly QuoteFulfillmentTerm OnQuoteAcceptance = new(Values.OnQuoteAcceptance);

    public QuoteFulfillmentTerm(string value)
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
    public static QuoteFulfillmentTerm FromCustom(string value)
    {
        return new QuoteFulfillmentTerm(value);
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

    public static bool operator ==(QuoteFulfillmentTerm value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(QuoteFulfillmentTerm value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(QuoteFulfillmentTerm value) => value.Value;

    public static explicit operator QuoteFulfillmentTerm(string value) => new(value);

    internal class QuoteFulfillmentTermSerializer : JsonConverter<QuoteFulfillmentTerm>
    {
        public override QuoteFulfillmentTerm Read(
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
            return new QuoteFulfillmentTerm(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            QuoteFulfillmentTerm value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override QuoteFulfillmentTerm ReadAsPropertyName(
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
            return new QuoteFulfillmentTerm(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            QuoteFulfillmentTerm value,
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
        public const string OnPayment = "ON_PAYMENT";

        public const string OnQuoteAcceptance = "ON_QUOTE_ACCEPTANCE";
    }
}

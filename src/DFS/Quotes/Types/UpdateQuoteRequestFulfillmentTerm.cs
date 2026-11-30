using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(UpdateQuoteRequestFulfillmentTerm.UpdateQuoteRequestFulfillmentTermSerializer)
)]
[Serializable]
public readonly record struct UpdateQuoteRequestFulfillmentTerm : IStringEnum
{
    public static readonly UpdateQuoteRequestFulfillmentTerm OnPayment = new(Values.OnPayment);

    public static readonly UpdateQuoteRequestFulfillmentTerm OnQuoteAcceptance = new(
        Values.OnQuoteAcceptance
    );

    public UpdateQuoteRequestFulfillmentTerm(string value)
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
    public static UpdateQuoteRequestFulfillmentTerm FromCustom(string value)
    {
        return new UpdateQuoteRequestFulfillmentTerm(value);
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

    public static bool operator ==(UpdateQuoteRequestFulfillmentTerm value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpdateQuoteRequestFulfillmentTerm value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpdateQuoteRequestFulfillmentTerm value) => value.Value;

    public static explicit operator UpdateQuoteRequestFulfillmentTerm(string value) => new(value);

    internal class UpdateQuoteRequestFulfillmentTermSerializer
        : JsonConverter<UpdateQuoteRequestFulfillmentTerm>
    {
        public override UpdateQuoteRequestFulfillmentTerm Read(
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
            return new UpdateQuoteRequestFulfillmentTerm(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateQuoteRequestFulfillmentTerm value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateQuoteRequestFulfillmentTerm ReadAsPropertyName(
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
            return new UpdateQuoteRequestFulfillmentTerm(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateQuoteRequestFulfillmentTerm value,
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

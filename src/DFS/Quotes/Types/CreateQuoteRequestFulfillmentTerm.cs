using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(CreateQuoteRequestFulfillmentTerm.CreateQuoteRequestFulfillmentTermSerializer)
)]
[Serializable]
public readonly record struct CreateQuoteRequestFulfillmentTerm : IStringEnum
{
    public static readonly CreateQuoteRequestFulfillmentTerm OnPayment = new(Values.OnPayment);

    public static readonly CreateQuoteRequestFulfillmentTerm OnQuoteAcceptance = new(
        Values.OnQuoteAcceptance
    );

    public CreateQuoteRequestFulfillmentTerm(string value)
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
    public static CreateQuoteRequestFulfillmentTerm FromCustom(string value)
    {
        return new CreateQuoteRequestFulfillmentTerm(value);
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

    public static bool operator ==(CreateQuoteRequestFulfillmentTerm value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CreateQuoteRequestFulfillmentTerm value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CreateQuoteRequestFulfillmentTerm value) => value.Value;

    public static explicit operator CreateQuoteRequestFulfillmentTerm(string value) => new(value);

    internal class CreateQuoteRequestFulfillmentTermSerializer
        : JsonConverter<CreateQuoteRequestFulfillmentTerm>
    {
        public override CreateQuoteRequestFulfillmentTerm Read(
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
            return new CreateQuoteRequestFulfillmentTerm(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateQuoteRequestFulfillmentTerm value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateQuoteRequestFulfillmentTerm ReadAsPropertyName(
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
            return new CreateQuoteRequestFulfillmentTerm(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateQuoteRequestFulfillmentTerm value,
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

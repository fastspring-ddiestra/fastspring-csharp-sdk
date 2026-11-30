using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(InvoiceRequestMode.InvoiceRequestModeSerializer))]
[Serializable]
public readonly record struct InvoiceRequestMode : IStringEnum
{
    public static readonly InvoiceRequestMode Test = new(Values.Test);

    public static readonly InvoiceRequestMode Live = new(Values.Live);

    public InvoiceRequestMode(string value)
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
    public static InvoiceRequestMode FromCustom(string value)
    {
        return new InvoiceRequestMode(value);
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

    public static bool operator ==(InvoiceRequestMode value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(InvoiceRequestMode value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(InvoiceRequestMode value) => value.Value;

    public static explicit operator InvoiceRequestMode(string value) => new(value);

    internal class InvoiceRequestModeSerializer : JsonConverter<InvoiceRequestMode>
    {
        public override InvoiceRequestMode Read(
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
            return new InvoiceRequestMode(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            InvoiceRequestMode value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override InvoiceRequestMode ReadAsPropertyName(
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
            return new InvoiceRequestMode(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            InvoiceRequestMode value,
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
        public const string Test = "TEST";

        public const string Live = "LIVE";
    }
}

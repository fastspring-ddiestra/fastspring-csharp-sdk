using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(InvoiceRequestContactsItemContactType.InvoiceRequestContactsItemContactTypeSerializer)
)]
[Serializable]
public readonly record struct InvoiceRequestContactsItemContactType : IStringEnum
{
    public static readonly InvoiceRequestContactsItemContactType DeliverTo = new(Values.DeliverTo);

    public static readonly InvoiceRequestContactsItemContactType BillTo = new(Values.BillTo);

    public InvoiceRequestContactsItemContactType(string value)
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
    public static InvoiceRequestContactsItemContactType FromCustom(string value)
    {
        return new InvoiceRequestContactsItemContactType(value);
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

    public static bool operator ==(InvoiceRequestContactsItemContactType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(InvoiceRequestContactsItemContactType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(InvoiceRequestContactsItemContactType value) =>
        value.Value;

    public static explicit operator InvoiceRequestContactsItemContactType(string value) =>
        new(value);

    internal class InvoiceRequestContactsItemContactTypeSerializer
        : JsonConverter<InvoiceRequestContactsItemContactType>
    {
        public override InvoiceRequestContactsItemContactType Read(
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
            return new InvoiceRequestContactsItemContactType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            InvoiceRequestContactsItemContactType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override InvoiceRequestContactsItemContactType ReadAsPropertyName(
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
            return new InvoiceRequestContactsItemContactType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            InvoiceRequestContactsItemContactType value,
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
        public const string DeliverTo = "deliverTo";

        public const string BillTo = "billTo";
    }
}

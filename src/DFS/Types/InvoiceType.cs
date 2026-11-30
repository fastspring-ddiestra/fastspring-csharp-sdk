using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(InvoiceType.InvoiceTypeSerializer))]
[Serializable]
public readonly record struct InvoiceType : IStringEnum
{
    public static readonly InvoiceType CreditMemo = new(Values.CreditMemo);

    public static readonly InvoiceType Invoice = new(Values.Invoice);

    public static readonly InvoiceType FullTaxRefund = new(Values.FullTaxRefund);

    public static readonly InvoiceType PartialRefund = new(Values.PartialRefund);

    public static readonly InvoiceType FullRefund = new(Values.FullRefund);

    public static readonly InvoiceType PaymentInvoice = new(Values.PaymentInvoice);

    public InvoiceType(string value)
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
    public static InvoiceType FromCustom(string value)
    {
        return new InvoiceType(value);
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

    public static bool operator ==(InvoiceType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(InvoiceType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(InvoiceType value) => value.Value;

    public static explicit operator InvoiceType(string value) => new(value);

    internal class InvoiceTypeSerializer : JsonConverter<InvoiceType>
    {
        public override InvoiceType Read(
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
            return new InvoiceType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            InvoiceType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override InvoiceType ReadAsPropertyName(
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
            return new InvoiceType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            InvoiceType value,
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
        public const string CreditMemo = "CREDIT_MEMO";

        public const string Invoice = "INVOICE";

        public const string FullTaxRefund = "FULL_TAX_REFUND";

        public const string PartialRefund = "PARTIAL_REFUND";

        public const string FullRefund = "FULL_REFUND";

        public const string PaymentInvoice = "PAYMENT_INVOICE";
    }
}

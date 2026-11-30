using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[JsonConverter(
    typeof(CreateProformaInvoiceRequestLanguage.CreateProformaInvoiceRequestLanguageSerializer)
)]
[Serializable]
public readonly record struct CreateProformaInvoiceRequestLanguage : IStringEnum
{
    public static readonly CreateProformaInvoiceRequestLanguage Ar = new(Values.Ar);

    public static readonly CreateProformaInvoiceRequestLanguage Cs = new(Values.Cs);

    public static readonly CreateProformaInvoiceRequestLanguage Da = new(Values.Da);

    public static readonly CreateProformaInvoiceRequestLanguage De = new(Values.De);

    public static readonly CreateProformaInvoiceRequestLanguage En = new(Values.En);

    public static readonly CreateProformaInvoiceRequestLanguage Es = new(Values.Es);

    public static readonly CreateProformaInvoiceRequestLanguage Fi = new(Values.Fi);

    public static readonly CreateProformaInvoiceRequestLanguage Fr = new(Values.Fr);

    public static readonly CreateProformaInvoiceRequestLanguage He = new(Values.He);

    public static readonly CreateProformaInvoiceRequestLanguage Hr = new(Values.Hr);

    public static readonly CreateProformaInvoiceRequestLanguage It = new(Values.It);

    public static readonly CreateProformaInvoiceRequestLanguage Ja = new(Values.Ja);

    public static readonly CreateProformaInvoiceRequestLanguage Ko = new(Values.Ko);

    public static readonly CreateProformaInvoiceRequestLanguage Nl = new(Values.Nl);

    public static readonly CreateProformaInvoiceRequestLanguage No = new(Values.No);

    public static readonly CreateProformaInvoiceRequestLanguage Pl = new(Values.Pl);

    public static readonly CreateProformaInvoiceRequestLanguage Pt = new(Values.Pt);

    public static readonly CreateProformaInvoiceRequestLanguage Ru = new(Values.Ru);

    public static readonly CreateProformaInvoiceRequestLanguage Sk = new(Values.Sk);

    public static readonly CreateProformaInvoiceRequestLanguage Sv = new(Values.Sv);

    public static readonly CreateProformaInvoiceRequestLanguage Tr = new(Values.Tr);

    public static readonly CreateProformaInvoiceRequestLanguage Zh = new(Values.Zh);

    public CreateProformaInvoiceRequestLanguage(string value)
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
    public static CreateProformaInvoiceRequestLanguage FromCustom(string value)
    {
        return new CreateProformaInvoiceRequestLanguage(value);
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

    public static bool operator ==(CreateProformaInvoiceRequestLanguage value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CreateProformaInvoiceRequestLanguage value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CreateProformaInvoiceRequestLanguage value) =>
        value.Value;

    public static explicit operator CreateProformaInvoiceRequestLanguage(string value) =>
        new(value);

    internal class CreateProformaInvoiceRequestLanguageSerializer
        : JsonConverter<CreateProformaInvoiceRequestLanguage>
    {
        public override CreateProformaInvoiceRequestLanguage Read(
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
            return new CreateProformaInvoiceRequestLanguage(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateProformaInvoiceRequestLanguage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateProformaInvoiceRequestLanguage ReadAsPropertyName(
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
            return new CreateProformaInvoiceRequestLanguage(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateProformaInvoiceRequestLanguage value,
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
        public const string Ar = "ar";

        public const string Cs = "cs";

        public const string Da = "da";

        public const string De = "de";

        public const string En = "en";

        public const string Es = "es";

        public const string Fi = "fi";

        public const string Fr = "fr";

        public const string He = "he";

        public const string Hr = "hr";

        public const string It = "it";

        public const string Ja = "ja";

        public const string Ko = "ko";

        public const string Nl = "nl";

        public const string No = "no";

        public const string Pl = "pl";

        public const string Pt = "pt";

        public const string Ru = "ru";

        public const string Sk = "sk";

        public const string Sv = "sv";

        public const string Tr = "tr";

        public const string Zh = "zh";
    }
}

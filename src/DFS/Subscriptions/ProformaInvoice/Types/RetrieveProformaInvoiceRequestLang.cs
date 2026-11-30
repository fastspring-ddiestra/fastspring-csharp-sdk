using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[JsonConverter(
    typeof(RetrieveProformaInvoiceRequestLang.RetrieveProformaInvoiceRequestLangSerializer)
)]
[Serializable]
public readonly record struct RetrieveProformaInvoiceRequestLang : IStringEnum
{
    public static readonly RetrieveProformaInvoiceRequestLang Ar = new(Values.Ar);

    public static readonly RetrieveProformaInvoiceRequestLang Cs = new(Values.Cs);

    public static readonly RetrieveProformaInvoiceRequestLang Da = new(Values.Da);

    public static readonly RetrieveProformaInvoiceRequestLang De = new(Values.De);

    public static readonly RetrieveProformaInvoiceRequestLang En = new(Values.En);

    public static readonly RetrieveProformaInvoiceRequestLang Es = new(Values.Es);

    public static readonly RetrieveProformaInvoiceRequestLang Fi = new(Values.Fi);

    public static readonly RetrieveProformaInvoiceRequestLang Fr = new(Values.Fr);

    public static readonly RetrieveProformaInvoiceRequestLang He = new(Values.He);

    public static readonly RetrieveProformaInvoiceRequestLang Hr = new(Values.Hr);

    public static readonly RetrieveProformaInvoiceRequestLang It = new(Values.It);

    public static readonly RetrieveProformaInvoiceRequestLang Ja = new(Values.Ja);

    public static readonly RetrieveProformaInvoiceRequestLang Ko = new(Values.Ko);

    public static readonly RetrieveProformaInvoiceRequestLang Nl = new(Values.Nl);

    public static readonly RetrieveProformaInvoiceRequestLang No = new(Values.No);

    public static readonly RetrieveProformaInvoiceRequestLang Pl = new(Values.Pl);

    public static readonly RetrieveProformaInvoiceRequestLang Pt = new(Values.Pt);

    public static readonly RetrieveProformaInvoiceRequestLang Ru = new(Values.Ru);

    public static readonly RetrieveProformaInvoiceRequestLang Sk = new(Values.Sk);

    public static readonly RetrieveProformaInvoiceRequestLang Sv = new(Values.Sv);

    public static readonly RetrieveProformaInvoiceRequestLang Tr = new(Values.Tr);

    public static readonly RetrieveProformaInvoiceRequestLang Zh = new(Values.Zh);

    public RetrieveProformaInvoiceRequestLang(string value)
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
    public static RetrieveProformaInvoiceRequestLang FromCustom(string value)
    {
        return new RetrieveProformaInvoiceRequestLang(value);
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

    public static bool operator ==(RetrieveProformaInvoiceRequestLang value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(RetrieveProformaInvoiceRequestLang value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(RetrieveProformaInvoiceRequestLang value) => value.Value;

    public static explicit operator RetrieveProformaInvoiceRequestLang(string value) => new(value);

    internal class RetrieveProformaInvoiceRequestLangSerializer
        : JsonConverter<RetrieveProformaInvoiceRequestLang>
    {
        public override RetrieveProformaInvoiceRequestLang Read(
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
            return new RetrieveProformaInvoiceRequestLang(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RetrieveProformaInvoiceRequestLang value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RetrieveProformaInvoiceRequestLang ReadAsPropertyName(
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
            return new RetrieveProformaInvoiceRequestLang(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RetrieveProformaInvoiceRequestLang value,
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

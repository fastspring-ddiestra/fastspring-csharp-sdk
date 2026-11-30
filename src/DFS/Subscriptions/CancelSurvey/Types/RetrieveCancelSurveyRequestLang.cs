using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[JsonConverter(typeof(RetrieveCancelSurveyRequestLang.RetrieveCancelSurveyRequestLangSerializer))]
[Serializable]
public readonly record struct RetrieveCancelSurveyRequestLang : IStringEnum
{
    public static readonly RetrieveCancelSurveyRequestLang Ar = new(Values.Ar);

    public static readonly RetrieveCancelSurveyRequestLang Cs = new(Values.Cs);

    public static readonly RetrieveCancelSurveyRequestLang Da = new(Values.Da);

    public static readonly RetrieveCancelSurveyRequestLang De = new(Values.De);

    public static readonly RetrieveCancelSurveyRequestLang En = new(Values.En);

    public static readonly RetrieveCancelSurveyRequestLang Es = new(Values.Es);

    public static readonly RetrieveCancelSurveyRequestLang Fi = new(Values.Fi);

    public static readonly RetrieveCancelSurveyRequestLang Fr = new(Values.Fr);

    public static readonly RetrieveCancelSurveyRequestLang Hr = new(Values.Hr);

    public static readonly RetrieveCancelSurveyRequestLang Hu = new(Values.Hu);

    public static readonly RetrieveCancelSurveyRequestLang It = new(Values.It);

    public static readonly RetrieveCancelSurveyRequestLang Iw = new(Values.Iw);

    public static readonly RetrieveCancelSurveyRequestLang Ja = new(Values.Ja);

    public static readonly RetrieveCancelSurveyRequestLang Ko = new(Values.Ko);

    public static readonly RetrieveCancelSurveyRequestLang Nl = new(Values.Nl);

    public static readonly RetrieveCancelSurveyRequestLang No = new(Values.No);

    public static readonly RetrieveCancelSurveyRequestLang Pl = new(Values.Pl);

    public static readonly RetrieveCancelSurveyRequestLang Pt = new(Values.Pt);

    public static readonly RetrieveCancelSurveyRequestLang Ru = new(Values.Ru);

    public static readonly RetrieveCancelSurveyRequestLang Sk = new(Values.Sk);

    public static readonly RetrieveCancelSurveyRequestLang Sv = new(Values.Sv);

    public static readonly RetrieveCancelSurveyRequestLang Tr = new(Values.Tr);

    public static readonly RetrieveCancelSurveyRequestLang Zh = new(Values.Zh);

    public RetrieveCancelSurveyRequestLang(string value)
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
    public static RetrieveCancelSurveyRequestLang FromCustom(string value)
    {
        return new RetrieveCancelSurveyRequestLang(value);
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

    public static bool operator ==(RetrieveCancelSurveyRequestLang value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(RetrieveCancelSurveyRequestLang value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(RetrieveCancelSurveyRequestLang value) => value.Value;

    public static explicit operator RetrieveCancelSurveyRequestLang(string value) => new(value);

    internal class RetrieveCancelSurveyRequestLangSerializer
        : JsonConverter<RetrieveCancelSurveyRequestLang>
    {
        public override RetrieveCancelSurveyRequestLang Read(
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
            return new RetrieveCancelSurveyRequestLang(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RetrieveCancelSurveyRequestLang value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RetrieveCancelSurveyRequestLang ReadAsPropertyName(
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
            return new RetrieveCancelSurveyRequestLang(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RetrieveCancelSurveyRequestLang value,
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

        public const string Hr = "hr";

        public const string Hu = "hu";

        public const string It = "it";

        public const string Iw = "iw";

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

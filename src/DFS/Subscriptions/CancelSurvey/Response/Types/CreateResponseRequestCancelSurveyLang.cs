using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[JsonConverter(
    typeof(CreateResponseRequestCancelSurveyLang.CreateResponseRequestCancelSurveyLangSerializer)
)]
[Serializable]
public readonly record struct CreateResponseRequestCancelSurveyLang : IStringEnum
{
    public static readonly CreateResponseRequestCancelSurveyLang Ar = new(Values.Ar);

    public static readonly CreateResponseRequestCancelSurveyLang Cs = new(Values.Cs);

    public static readonly CreateResponseRequestCancelSurveyLang Da = new(Values.Da);

    public static readonly CreateResponseRequestCancelSurveyLang De = new(Values.De);

    public static readonly CreateResponseRequestCancelSurveyLang En = new(Values.En);

    public static readonly CreateResponseRequestCancelSurveyLang Es = new(Values.Es);

    public static readonly CreateResponseRequestCancelSurveyLang Fi = new(Values.Fi);

    public static readonly CreateResponseRequestCancelSurveyLang Fr = new(Values.Fr);

    public static readonly CreateResponseRequestCancelSurveyLang Hr = new(Values.Hr);

    public static readonly CreateResponseRequestCancelSurveyLang Hu = new(Values.Hu);

    public static readonly CreateResponseRequestCancelSurveyLang It = new(Values.It);

    public static readonly CreateResponseRequestCancelSurveyLang Iw = new(Values.Iw);

    public static readonly CreateResponseRequestCancelSurveyLang Ja = new(Values.Ja);

    public static readonly CreateResponseRequestCancelSurveyLang Ko = new(Values.Ko);

    public static readonly CreateResponseRequestCancelSurveyLang Nl = new(Values.Nl);

    public static readonly CreateResponseRequestCancelSurveyLang No = new(Values.No);

    public static readonly CreateResponseRequestCancelSurveyLang Pl = new(Values.Pl);

    public static readonly CreateResponseRequestCancelSurveyLang Pt = new(Values.Pt);

    public static readonly CreateResponseRequestCancelSurveyLang Ru = new(Values.Ru);

    public static readonly CreateResponseRequestCancelSurveyLang Sk = new(Values.Sk);

    public static readonly CreateResponseRequestCancelSurveyLang Sv = new(Values.Sv);

    public static readonly CreateResponseRequestCancelSurveyLang Tr = new(Values.Tr);

    public static readonly CreateResponseRequestCancelSurveyLang Zh = new(Values.Zh);

    public CreateResponseRequestCancelSurveyLang(string value)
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
    public static CreateResponseRequestCancelSurveyLang FromCustom(string value)
    {
        return new CreateResponseRequestCancelSurveyLang(value);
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

    public static bool operator ==(CreateResponseRequestCancelSurveyLang value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CreateResponseRequestCancelSurveyLang value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CreateResponseRequestCancelSurveyLang value) =>
        value.Value;

    public static explicit operator CreateResponseRequestCancelSurveyLang(string value) =>
        new(value);

    internal class CreateResponseRequestCancelSurveyLangSerializer
        : JsonConverter<CreateResponseRequestCancelSurveyLang>
    {
        public override CreateResponseRequestCancelSurveyLang Read(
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
            return new CreateResponseRequestCancelSurveyLang(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateResponseRequestCancelSurveyLang value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateResponseRequestCancelSurveyLang ReadAsPropertyName(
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
            return new CreateResponseRequestCancelSurveyLang(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateResponseRequestCancelSurveyLang value,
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

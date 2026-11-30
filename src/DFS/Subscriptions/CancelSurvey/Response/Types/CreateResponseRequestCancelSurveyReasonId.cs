using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[JsonConverter(
    typeof(CreateResponseRequestCancelSurveyReasonId.CreateResponseRequestCancelSurveyReasonIdSerializer)
)]
[Serializable]
public readonly record struct CreateResponseRequestCancelSurveyReasonId : IStringEnum
{
    public static readonly CreateResponseRequestCancelSurveyReasonId One = new(Values.One);

    public static readonly CreateResponseRequestCancelSurveyReasonId Two = new(Values.Two);

    public static readonly CreateResponseRequestCancelSurveyReasonId Three = new(Values.Three);

    public static readonly CreateResponseRequestCancelSurveyReasonId Four = new(Values.Four);

    public static readonly CreateResponseRequestCancelSurveyReasonId Five = new(Values.Five);

    public static readonly CreateResponseRequestCancelSurveyReasonId Six = new(Values.Six);

    public static readonly CreateResponseRequestCancelSurveyReasonId Seven = new(Values.Seven);

    public CreateResponseRequestCancelSurveyReasonId(string value)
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
    public static CreateResponseRequestCancelSurveyReasonId FromCustom(string value)
    {
        return new CreateResponseRequestCancelSurveyReasonId(value);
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

    public static bool operator ==(
        CreateResponseRequestCancelSurveyReasonId value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        CreateResponseRequestCancelSurveyReasonId value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(CreateResponseRequestCancelSurveyReasonId value) =>
        value.Value;

    public static explicit operator CreateResponseRequestCancelSurveyReasonId(string value) =>
        new(value);

    internal class CreateResponseRequestCancelSurveyReasonIdSerializer
        : JsonConverter<CreateResponseRequestCancelSurveyReasonId>
    {
        public override CreateResponseRequestCancelSurveyReasonId Read(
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
            return new CreateResponseRequestCancelSurveyReasonId(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateResponseRequestCancelSurveyReasonId value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateResponseRequestCancelSurveyReasonId ReadAsPropertyName(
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
            return new CreateResponseRequestCancelSurveyReasonId(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateResponseRequestCancelSurveyReasonId value,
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
        public const string One = "1";

        public const string Two = "2";

        public const string Three = "3";

        public const string Four = "4";

        public const string Five = "5";

        public const string Six = "6";

        public const string Seven = "7";
    }
}

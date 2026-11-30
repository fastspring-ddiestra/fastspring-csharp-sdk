using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions.CancelSurvey;

[JsonConverter(
    typeof(CreateResponseRequestCancelSurveyReasonName.CreateResponseRequestCancelSurveyReasonNameSerializer)
)]
[Serializable]
public readonly record struct CreateResponseRequestCancelSurveyReasonName : IStringEnum
{
    public static readonly CreateResponseRequestCancelSurveyReasonName Cost = new(Values.Cost);

    public static readonly CreateResponseRequestCancelSurveyReasonName Need = new(Values.Need);

    public static readonly CreateResponseRequestCancelSurveyReasonName Usability = new(
        Values.Usability
    );

    public static readonly CreateResponseRequestCancelSurveyReasonName Support = new(
        Values.Support
    );

    public static readonly CreateResponseRequestCancelSurveyReasonName Integration = new(
        Values.Integration
    );

    public static readonly CreateResponseRequestCancelSurveyReasonName Alternative = new(
        Values.Alternative
    );

    public static readonly CreateResponseRequestCancelSurveyReasonName Other = new(Values.Other);

    public CreateResponseRequestCancelSurveyReasonName(string value)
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
    public static CreateResponseRequestCancelSurveyReasonName FromCustom(string value)
    {
        return new CreateResponseRequestCancelSurveyReasonName(value);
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
        CreateResponseRequestCancelSurveyReasonName value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        CreateResponseRequestCancelSurveyReasonName value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(CreateResponseRequestCancelSurveyReasonName value) =>
        value.Value;

    public static explicit operator CreateResponseRequestCancelSurveyReasonName(string value) =>
        new(value);

    internal class CreateResponseRequestCancelSurveyReasonNameSerializer
        : JsonConverter<CreateResponseRequestCancelSurveyReasonName>
    {
        public override CreateResponseRequestCancelSurveyReasonName Read(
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
            return new CreateResponseRequestCancelSurveyReasonName(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateResponseRequestCancelSurveyReasonName value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateResponseRequestCancelSurveyReasonName ReadAsPropertyName(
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
            return new CreateResponseRequestCancelSurveyReasonName(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateResponseRequestCancelSurveyReasonName value,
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
        public const string Cost = "cost";

        public const string Need = "need";

        public const string Usability = "usability";

        public const string Support = "support";

        public const string Integration = "integration";

        public const string Alternative = "alternative";

        public const string Other = "other";
    }
}

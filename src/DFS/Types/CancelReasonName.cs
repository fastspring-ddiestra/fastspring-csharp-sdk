using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(CancelReasonName.CancelReasonNameSerializer))]
[Serializable]
public readonly record struct CancelReasonName : IStringEnum
{
    public static readonly CancelReasonName Cost = new(Values.Cost);

    public static readonly CancelReasonName Need = new(Values.Need);

    public static readonly CancelReasonName Usability = new(Values.Usability);

    public static readonly CancelReasonName Support = new(Values.Support);

    public static readonly CancelReasonName Integration = new(Values.Integration);

    public static readonly CancelReasonName Alternative = new(Values.Alternative);

    public static readonly CancelReasonName Other = new(Values.Other);

    public CancelReasonName(string value)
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
    public static CancelReasonName FromCustom(string value)
    {
        return new CancelReasonName(value);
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

    public static bool operator ==(CancelReasonName value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CancelReasonName value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CancelReasonName value) => value.Value;

    public static explicit operator CancelReasonName(string value) => new(value);

    internal class CancelReasonNameSerializer : JsonConverter<CancelReasonName>
    {
        public override CancelReasonName Read(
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
            return new CancelReasonName(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CancelReasonName value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CancelReasonName ReadAsPropertyName(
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
            return new CancelReasonName(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CancelReasonName value,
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

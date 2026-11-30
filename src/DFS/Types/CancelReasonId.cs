using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(CancelReasonId.CancelReasonIdSerializer))]
[Serializable]
public readonly record struct CancelReasonId : IStringEnum
{
    public static readonly CancelReasonId One = new(Values.One);

    public static readonly CancelReasonId Two = new(Values.Two);

    public static readonly CancelReasonId Three = new(Values.Three);

    public static readonly CancelReasonId Four = new(Values.Four);

    public static readonly CancelReasonId Five = new(Values.Five);

    public static readonly CancelReasonId Six = new(Values.Six);

    public static readonly CancelReasonId Seven = new(Values.Seven);

    public CancelReasonId(string value)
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
    public static CancelReasonId FromCustom(string value)
    {
        return new CancelReasonId(value);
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

    public static bool operator ==(CancelReasonId value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CancelReasonId value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CancelReasonId value) => value.Value;

    public static explicit operator CancelReasonId(string value) => new(value);

    internal class CancelReasonIdSerializer : JsonConverter<CancelReasonId>
    {
        public override CancelReasonId Read(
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
            return new CancelReasonId(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CancelReasonId value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CancelReasonId ReadAsPropertyName(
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
            return new CancelReasonId(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CancelReasonId value,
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

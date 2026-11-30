using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(PostReturnsRequestReturnsItemRefundType.PostReturnsRequestReturnsItemRefundTypeSerializer)
)]
[Serializable]
public readonly record struct PostReturnsRequestReturnsItemRefundType : IStringEnum
{
    public static readonly PostReturnsRequestReturnsItemRefundType Full = new(Values.Full);

    public static readonly PostReturnsRequestReturnsItemRefundType Partial = new(Values.Partial);

    public PostReturnsRequestReturnsItemRefundType(string value)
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
    public static PostReturnsRequestReturnsItemRefundType FromCustom(string value)
    {
        return new PostReturnsRequestReturnsItemRefundType(value);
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

    public static bool operator ==(PostReturnsRequestReturnsItemRefundType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PostReturnsRequestReturnsItemRefundType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PostReturnsRequestReturnsItemRefundType value) =>
        value.Value;

    public static explicit operator PostReturnsRequestReturnsItemRefundType(string value) =>
        new(value);

    internal class PostReturnsRequestReturnsItemRefundTypeSerializer
        : JsonConverter<PostReturnsRequestReturnsItemRefundType>
    {
        public override PostReturnsRequestReturnsItemRefundType Read(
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
            return new PostReturnsRequestReturnsItemRefundType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PostReturnsRequestReturnsItemRefundType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PostReturnsRequestReturnsItemRefundType ReadAsPropertyName(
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
            return new PostReturnsRequestReturnsItemRefundType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PostReturnsRequestReturnsItemRefundType value,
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
        public const string Full = "FULL";

        public const string Partial = "PARTIAL";
    }
}

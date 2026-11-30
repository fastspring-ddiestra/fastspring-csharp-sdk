using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(DiscountConfigType.DiscountConfigTypeSerializer))]
[Serializable]
public readonly record struct DiscountConfigType : IStringEnum
{
    public static readonly DiscountConfigType Percent = new(Values.Percent);

    public static readonly DiscountConfigType Flat = new(Values.Flat);

    public DiscountConfigType(string value)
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
    public static DiscountConfigType FromCustom(string value)
    {
        return new DiscountConfigType(value);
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

    public static bool operator ==(DiscountConfigType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DiscountConfigType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DiscountConfigType value) => value.Value;

    public static explicit operator DiscountConfigType(string value) => new(value);

    internal class DiscountConfigTypeSerializer : JsonConverter<DiscountConfigType>
    {
        public override DiscountConfigType Read(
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
            return new DiscountConfigType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DiscountConfigType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DiscountConfigType ReadAsPropertyName(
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
            return new DiscountConfigType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DiscountConfigType value,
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
        public const string Percent = "percent";

        public const string Flat = "flat";
    }
}

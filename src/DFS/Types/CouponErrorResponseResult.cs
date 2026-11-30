using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(CouponErrorResponseResult.CouponErrorResponseResultSerializer))]
[Serializable]
public readonly record struct CouponErrorResponseResult : IStringEnum
{
    public static readonly CouponErrorResponseResult Error = new(Values.Error);

    public CouponErrorResponseResult(string value)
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
    public static CouponErrorResponseResult FromCustom(string value)
    {
        return new CouponErrorResponseResult(value);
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

    public static bool operator ==(CouponErrorResponseResult value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CouponErrorResponseResult value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CouponErrorResponseResult value) => value.Value;

    public static explicit operator CouponErrorResponseResult(string value) => new(value);

    internal class CouponErrorResponseResultSerializer : JsonConverter<CouponErrorResponseResult>
    {
        public override CouponErrorResponseResult Read(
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
            return new CouponErrorResponseResult(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CouponErrorResponseResult value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CouponErrorResponseResult ReadAsPropertyName(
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
            return new CouponErrorResponseResult(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CouponErrorResponseResult value,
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
        public const string Error = "error";
    }
}

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(UpsertSuccessResponseAction.UpsertSuccessResponseActionSerializer))]
[Serializable]
public readonly record struct UpsertSuccessResponseAction : IStringEnum
{
    public static readonly UpsertSuccessResponseAction CouponCreate = new(Values.CouponCreate);

    public static readonly UpsertSuccessResponseAction CouponUpdate = new(Values.CouponUpdate);

    public UpsertSuccessResponseAction(string value)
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
    public static UpsertSuccessResponseAction FromCustom(string value)
    {
        return new UpsertSuccessResponseAction(value);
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

    public static bool operator ==(UpsertSuccessResponseAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpsertSuccessResponseAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpsertSuccessResponseAction value) => value.Value;

    public static explicit operator UpsertSuccessResponseAction(string value) => new(value);

    internal class UpsertSuccessResponseActionSerializer
        : JsonConverter<UpsertSuccessResponseAction>
    {
        public override UpsertSuccessResponseAction Read(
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
            return new UpsertSuccessResponseAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpsertSuccessResponseAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpsertSuccessResponseAction ReadAsPropertyName(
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
            return new UpsertSuccessResponseAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpsertSuccessResponseAction value,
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
        public const string CouponCreate = "coupon.create";

        public const string CouponUpdate = "coupon.update";
    }
}

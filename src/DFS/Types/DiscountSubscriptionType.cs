using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(DiscountSubscriptionType.DiscountSubscriptionTypeSerializer))]
[Serializable]
public readonly record struct DiscountSubscriptionType : IStringEnum
{
    public static readonly DiscountSubscriptionType Amount = new(Values.Amount);

    public static readonly DiscountSubscriptionType Percent = new(Values.Percent);

    public DiscountSubscriptionType(string value)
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
    public static DiscountSubscriptionType FromCustom(string value)
    {
        return new DiscountSubscriptionType(value);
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

    public static bool operator ==(DiscountSubscriptionType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DiscountSubscriptionType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DiscountSubscriptionType value) => value.Value;

    public static explicit operator DiscountSubscriptionType(string value) => new(value);

    internal class DiscountSubscriptionTypeSerializer : JsonConverter<DiscountSubscriptionType>
    {
        public override DiscountSubscriptionType Read(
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
            return new DiscountSubscriptionType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DiscountSubscriptionType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DiscountSubscriptionType ReadAsPropertyName(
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
            return new DiscountSubscriptionType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DiscountSubscriptionType value,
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
        public const string Amount = "amount";

        public const string Percent = "percent";
    }
}

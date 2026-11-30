using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemPricingInterval.GetProductsByPthProductsItemPricingIntervalSerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemPricingInterval : IStringEnum
{
    public static readonly GetProductsByPthProductsItemPricingInterval Week = new(Values.Week);

    public static readonly GetProductsByPthProductsItemPricingInterval Month = new(Values.Month);

    public static readonly GetProductsByPthProductsItemPricingInterval Year = new(Values.Year);

    public GetProductsByPthProductsItemPricingInterval(string value)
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
    public static GetProductsByPthProductsItemPricingInterval FromCustom(string value)
    {
        return new GetProductsByPthProductsItemPricingInterval(value);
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
        GetProductsByPthProductsItemPricingInterval value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetProductsByPthProductsItemPricingInterval value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(GetProductsByPthProductsItemPricingInterval value) =>
        value.Value;

    public static explicit operator GetProductsByPthProductsItemPricingInterval(string value) =>
        new(value);

    internal class GetProductsByPthProductsItemPricingIntervalSerializer
        : JsonConverter<GetProductsByPthProductsItemPricingInterval>
    {
        public override GetProductsByPthProductsItemPricingInterval Read(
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
            return new GetProductsByPthProductsItemPricingInterval(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingInterval value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemPricingInterval ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemPricingInterval(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingInterval value,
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
        public const string Week = "week";

        public const string Month = "month";

        public const string Year = "year";
    }
}

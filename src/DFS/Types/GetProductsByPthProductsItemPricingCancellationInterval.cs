using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemPricingCancellationInterval.GetProductsByPthProductsItemPricingCancellationIntervalSerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemPricingCancellationInterval : IStringEnum
{
    public static readonly GetProductsByPthProductsItemPricingCancellationInterval Day = new(
        Values.Day
    );

    public static readonly GetProductsByPthProductsItemPricingCancellationInterval Week = new(
        Values.Week
    );

    public static readonly GetProductsByPthProductsItemPricingCancellationInterval Month = new(
        Values.Month
    );

    public GetProductsByPthProductsItemPricingCancellationInterval(string value)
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
    public static GetProductsByPthProductsItemPricingCancellationInterval FromCustom(string value)
    {
        return new GetProductsByPthProductsItemPricingCancellationInterval(value);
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
        GetProductsByPthProductsItemPricingCancellationInterval value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetProductsByPthProductsItemPricingCancellationInterval value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        GetProductsByPthProductsItemPricingCancellationInterval value
    ) => value.Value;

    public static explicit operator GetProductsByPthProductsItemPricingCancellationInterval(
        string value
    ) => new(value);

    internal class GetProductsByPthProductsItemPricingCancellationIntervalSerializer
        : JsonConverter<GetProductsByPthProductsItemPricingCancellationInterval>
    {
        public override GetProductsByPthProductsItemPricingCancellationInterval Read(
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
            return new GetProductsByPthProductsItemPricingCancellationInterval(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingCancellationInterval value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemPricingCancellationInterval ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemPricingCancellationInterval(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingCancellationInterval value,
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
        public const string Day = "day";

        public const string Week = "week";

        public const string Month = "month";
    }
}

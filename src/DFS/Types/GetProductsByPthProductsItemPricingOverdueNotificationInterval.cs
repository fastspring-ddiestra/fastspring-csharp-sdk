using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemPricingOverdueNotificationInterval.GetProductsByPthProductsItemPricingOverdueNotificationIntervalSerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemPricingOverdueNotificationInterval
    : IStringEnum
{
    public static readonly GetProductsByPthProductsItemPricingOverdueNotificationInterval Day = new(
        Values.Day
    );

    public static readonly GetProductsByPthProductsItemPricingOverdueNotificationInterval Week =
        new(Values.Week);

    public static readonly GetProductsByPthProductsItemPricingOverdueNotificationInterval Month =
        new(Values.Month);

    public static readonly GetProductsByPthProductsItemPricingOverdueNotificationInterval Year =
        new(Values.Year);

    public GetProductsByPthProductsItemPricingOverdueNotificationInterval(string value)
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
    public static GetProductsByPthProductsItemPricingOverdueNotificationInterval FromCustom(
        string value
    )
    {
        return new GetProductsByPthProductsItemPricingOverdueNotificationInterval(value);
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
        GetProductsByPthProductsItemPricingOverdueNotificationInterval value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetProductsByPthProductsItemPricingOverdueNotificationInterval value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        GetProductsByPthProductsItemPricingOverdueNotificationInterval value
    ) => value.Value;

    public static explicit operator GetProductsByPthProductsItemPricingOverdueNotificationInterval(
        string value
    ) => new(value);

    internal class GetProductsByPthProductsItemPricingOverdueNotificationIntervalSerializer
        : JsonConverter<GetProductsByPthProductsItemPricingOverdueNotificationInterval>
    {
        public override GetProductsByPthProductsItemPricingOverdueNotificationInterval Read(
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
            return new GetProductsByPthProductsItemPricingOverdueNotificationInterval(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingOverdueNotificationInterval value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemPricingOverdueNotificationInterval ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemPricingOverdueNotificationInterval(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingOverdueNotificationInterval value,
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

        public const string Year = "year";
    }
}

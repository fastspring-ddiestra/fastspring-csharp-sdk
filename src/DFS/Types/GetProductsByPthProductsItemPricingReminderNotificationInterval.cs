using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemPricingReminderNotificationInterval.GetProductsByPthProductsItemPricingReminderNotificationIntervalSerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemPricingReminderNotificationInterval
    : IStringEnum
{
    public static readonly GetProductsByPthProductsItemPricingReminderNotificationInterval Day =
        new(Values.Day);

    public static readonly GetProductsByPthProductsItemPricingReminderNotificationInterval Week =
        new(Values.Week);

    public static readonly GetProductsByPthProductsItemPricingReminderNotificationInterval Month =
        new(Values.Month);

    public static readonly GetProductsByPthProductsItemPricingReminderNotificationInterval Year =
        new(Values.Year);

    public GetProductsByPthProductsItemPricingReminderNotificationInterval(string value)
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
    public static GetProductsByPthProductsItemPricingReminderNotificationInterval FromCustom(
        string value
    )
    {
        return new GetProductsByPthProductsItemPricingReminderNotificationInterval(value);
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
        GetProductsByPthProductsItemPricingReminderNotificationInterval value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetProductsByPthProductsItemPricingReminderNotificationInterval value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        GetProductsByPthProductsItemPricingReminderNotificationInterval value
    ) => value.Value;

    public static explicit operator GetProductsByPthProductsItemPricingReminderNotificationInterval(
        string value
    ) => new(value);

    internal class GetProductsByPthProductsItemPricingReminderNotificationIntervalSerializer
        : JsonConverter<GetProductsByPthProductsItemPricingReminderNotificationInterval>
    {
        public override GetProductsByPthProductsItemPricingReminderNotificationInterval Read(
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
            return new GetProductsByPthProductsItemPricingReminderNotificationInterval(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingReminderNotificationInterval value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemPricingReminderNotificationInterval ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemPricingReminderNotificationInterval(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingReminderNotificationInterval value,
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

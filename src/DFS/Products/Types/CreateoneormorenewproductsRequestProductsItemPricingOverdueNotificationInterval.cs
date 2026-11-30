using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval.CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationIntervalSerializer)
)]
[Serializable]
public readonly record struct CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval
    : IStringEnum
{
    public static readonly CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval Day =
        new(Values.Day);

    public static readonly CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval Week =
        new(Values.Week);

    public static readonly CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval Month =
        new(Values.Month);

    public static readonly CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval Year =
        new(Values.Year);

    public CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval(
        string value
    )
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
    public static CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval FromCustom(
        string value
    )
    {
        return new CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval(
            value
        );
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
        CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval value
    ) => value.Value;

    public static explicit operator CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval(
        string value
    ) => new(value);

    internal class CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationIntervalSerializer
        : JsonConverter<CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval>
    {
        public override CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval Read(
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
            return new CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval ReadAsPropertyName(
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
            return new CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateoneormorenewproductsRequestProductsItemPricingOverdueNotificationInterval value,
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

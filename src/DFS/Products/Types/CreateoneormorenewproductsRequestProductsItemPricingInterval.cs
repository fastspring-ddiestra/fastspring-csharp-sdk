using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(CreateoneormorenewproductsRequestProductsItemPricingInterval.CreateoneormorenewproductsRequestProductsItemPricingIntervalSerializer)
)]
[Serializable]
public readonly record struct CreateoneormorenewproductsRequestProductsItemPricingInterval
    : IStringEnum
{
    public static readonly CreateoneormorenewproductsRequestProductsItemPricingInterval Week = new(
        Values.Week
    );

    public static readonly CreateoneormorenewproductsRequestProductsItemPricingInterval Month = new(
        Values.Month
    );

    public static readonly CreateoneormorenewproductsRequestProductsItemPricingInterval Year = new(
        Values.Year
    );

    public CreateoneormorenewproductsRequestProductsItemPricingInterval(string value)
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
    public static CreateoneormorenewproductsRequestProductsItemPricingInterval FromCustom(
        string value
    )
    {
        return new CreateoneormorenewproductsRequestProductsItemPricingInterval(value);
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
        CreateoneormorenewproductsRequestProductsItemPricingInterval value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        CreateoneormorenewproductsRequestProductsItemPricingInterval value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        CreateoneormorenewproductsRequestProductsItemPricingInterval value
    ) => value.Value;

    public static explicit operator CreateoneormorenewproductsRequestProductsItemPricingInterval(
        string value
    ) => new(value);

    internal class CreateoneormorenewproductsRequestProductsItemPricingIntervalSerializer
        : JsonConverter<CreateoneormorenewproductsRequestProductsItemPricingInterval>
    {
        public override CreateoneormorenewproductsRequestProductsItemPricingInterval Read(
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
            return new CreateoneormorenewproductsRequestProductsItemPricingInterval(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateoneormorenewproductsRequestProductsItemPricingInterval value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateoneormorenewproductsRequestProductsItemPricingInterval ReadAsPropertyName(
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
            return new CreateoneormorenewproductsRequestProductsItemPricingInterval(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateoneormorenewproductsRequestProductsItemPricingInterval value,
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

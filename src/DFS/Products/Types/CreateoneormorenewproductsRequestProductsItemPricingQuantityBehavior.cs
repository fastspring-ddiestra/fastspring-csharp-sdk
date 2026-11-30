using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior.CreateoneormorenewproductsRequestProductsItemPricingQuantityBehaviorSerializer)
)]
[Serializable]
public readonly record struct CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior
    : IStringEnum
{
    public static readonly CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior Allow =
        new(Values.Allow);

    public static readonly CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior Lock =
        new(Values.Lock);

    public static readonly CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior Hide =
        new(Values.Hide);

    public CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior(string value)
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
    public static CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior FromCustom(
        string value
    )
    {
        return new CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior(value);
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
        CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior value
    ) => value.Value;

    public static explicit operator CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior(
        string value
    ) => new(value);

    internal class CreateoneormorenewproductsRequestProductsItemPricingQuantityBehaviorSerializer
        : JsonConverter<CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior>
    {
        public override CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior Read(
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
            return new CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior ReadAsPropertyName(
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
            return new CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateoneormorenewproductsRequestProductsItemPricingQuantityBehavior value,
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
        public const string Allow = "allow";

        public const string Lock = "lock";

        public const string Hide = "hide";
    }
}

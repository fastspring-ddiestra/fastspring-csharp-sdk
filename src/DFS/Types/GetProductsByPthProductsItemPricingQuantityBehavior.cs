using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemPricingQuantityBehavior.GetProductsByPthProductsItemPricingQuantityBehaviorSerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemPricingQuantityBehavior : IStringEnum
{
    public static readonly GetProductsByPthProductsItemPricingQuantityBehavior Allow = new(
        Values.Allow
    );

    public static readonly GetProductsByPthProductsItemPricingQuantityBehavior Lock = new(
        Values.Lock
    );

    public static readonly GetProductsByPthProductsItemPricingQuantityBehavior Hide = new(
        Values.Hide
    );

    public GetProductsByPthProductsItemPricingQuantityBehavior(string value)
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
    public static GetProductsByPthProductsItemPricingQuantityBehavior FromCustom(string value)
    {
        return new GetProductsByPthProductsItemPricingQuantityBehavior(value);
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
        GetProductsByPthProductsItemPricingQuantityBehavior value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetProductsByPthProductsItemPricingQuantityBehavior value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        GetProductsByPthProductsItemPricingQuantityBehavior value
    ) => value.Value;

    public static explicit operator GetProductsByPthProductsItemPricingQuantityBehavior(
        string value
    ) => new(value);

    internal class GetProductsByPthProductsItemPricingQuantityBehaviorSerializer
        : JsonConverter<GetProductsByPthProductsItemPricingQuantityBehavior>
    {
        public override GetProductsByPthProductsItemPricingQuantityBehavior Read(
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
            return new GetProductsByPthProductsItemPricingQuantityBehavior(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingQuantityBehavior value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemPricingQuantityBehavior ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemPricingQuantityBehavior(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemPricingQuantityBehavior value,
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

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemOffersItemType.GetProductsByPthProductsItemOffersItemTypeSerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemOffersItemType : IStringEnum
{
    public static readonly GetProductsByPthProductsItemOffersItemType Upsell = new(Values.Upsell);

    public static readonly GetProductsByPthProductsItemOffersItemType Downsell = new(
        Values.Downsell
    );

    public static readonly GetProductsByPthProductsItemOffersItemType CrossSell = new(
        Values.CrossSell
    );

    public static readonly GetProductsByPthProductsItemOffersItemType Upgrade = new(Values.Upgrade);

    public static readonly GetProductsByPthProductsItemOffersItemType Crossgrade = new(
        Values.Crossgrade
    );

    public static readonly GetProductsByPthProductsItemOffersItemType Downgrade = new(
        Values.Downgrade
    );

    public static readonly GetProductsByPthProductsItemOffersItemType Addon = new(Values.Addon);

    public static readonly GetProductsByPthProductsItemOffersItemType Alternatives = new(
        Values.Alternatives
    );

    public GetProductsByPthProductsItemOffersItemType(string value)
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
    public static GetProductsByPthProductsItemOffersItemType FromCustom(string value)
    {
        return new GetProductsByPthProductsItemOffersItemType(value);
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
        GetProductsByPthProductsItemOffersItemType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetProductsByPthProductsItemOffersItemType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(GetProductsByPthProductsItemOffersItemType value) =>
        value.Value;

    public static explicit operator GetProductsByPthProductsItemOffersItemType(string value) =>
        new(value);

    internal class GetProductsByPthProductsItemOffersItemTypeSerializer
        : JsonConverter<GetProductsByPthProductsItemOffersItemType>
    {
        public override GetProductsByPthProductsItemOffersItemType Read(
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
            return new GetProductsByPthProductsItemOffersItemType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemOffersItemType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemOffersItemType ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemOffersItemType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemOffersItemType value,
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
        public const string Upsell = "upsell";

        public const string Downsell = "downsell";

        public const string CrossSell = "cross-sell";

        public const string Upgrade = "upgrade";

        public const string Crossgrade = "crossgrade";

        public const string Downgrade = "downgrade";

        public const string Addon = "addon";

        public const string Alternatives = "alternatives";
    }
}

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType.GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemTypeSerializer)
)]
[Serializable]
public readonly record struct GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType
    : IStringEnum
{
    public static readonly GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType Addon =
        new(Values.Addon);

    public static readonly GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType Alternatives =
        new(Values.Alternatives);

    public static readonly GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType CrossSell =
        new(Values.CrossSell);

    public static readonly GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType Crossgrade =
        new(Values.Crossgrade);

    public static readonly GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType Downgrade =
        new(Values.Downgrade);

    public static readonly GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType Downsell =
        new(Values.Downsell);

    public static readonly GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType Upsell =
        new(Values.Upsell);

    public static readonly GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType Upgrade =
        new(Values.Upgrade);

    public GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType(string value)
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
    public static GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType FromCustom(
        string value
    )
    {
        return new GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType(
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
        GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType value
    ) => value.Value;

    public static explicit operator GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType(
        string value
    ) => new(value);

    internal class GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemTypeSerializer
        : JsonConverter<GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType>
    {
        public override GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType Read(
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
            return new GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType ReadAsPropertyName(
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
            return new GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetAllOffersforProductByOfferTypeSuccessResponseProductsItemOffersItemType value,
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
        public const string Addon = "addon";

        public const string Alternatives = "alternatives";

        public const string CrossSell = "cross-sell";

        public const string Crossgrade = "crossgrade";

        public const string Downgrade = "downgrade";

        public const string Downsell = "downsell";

        public const string Upsell = "upsell";

        public const string Upgrade = "upgrade";
    }
}

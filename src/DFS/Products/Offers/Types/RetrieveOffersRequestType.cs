using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Products;

[JsonConverter(typeof(RetrieveOffersRequestType.RetrieveOffersRequestTypeSerializer))]
[Serializable]
public readonly record struct RetrieveOffersRequestType : IStringEnum
{
    public static readonly RetrieveOffersRequestType Addon = new(Values.Addon);

    public static readonly RetrieveOffersRequestType Alternatives = new(Values.Alternatives);

    public static readonly RetrieveOffersRequestType CrossSell = new(Values.CrossSell);

    public static readonly RetrieveOffersRequestType Crossgrade = new(Values.Crossgrade);

    public static readonly RetrieveOffersRequestType Downgrade = new(Values.Downgrade);

    public static readonly RetrieveOffersRequestType Downsell = new(Values.Downsell);

    public static readonly RetrieveOffersRequestType Upsell = new(Values.Upsell);

    public static readonly RetrieveOffersRequestType Upgrade = new(Values.Upgrade);

    public RetrieveOffersRequestType(string value)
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
    public static RetrieveOffersRequestType FromCustom(string value)
    {
        return new RetrieveOffersRequestType(value);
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

    public static bool operator ==(RetrieveOffersRequestType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(RetrieveOffersRequestType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(RetrieveOffersRequestType value) => value.Value;

    public static explicit operator RetrieveOffersRequestType(string value) => new(value);

    internal class RetrieveOffersRequestTypeSerializer : JsonConverter<RetrieveOffersRequestType>
    {
        public override RetrieveOffersRequestType Read(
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
            return new RetrieveOffersRequestType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RetrieveOffersRequestType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RetrieveOffersRequestType ReadAsPropertyName(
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
            return new RetrieveOffersRequestType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RetrieveOffersRequestType value,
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

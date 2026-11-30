using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemFormat.GetProductsByPthProductsItemFormatSerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemFormat : IStringEnum
{
    public static readonly GetProductsByPthProductsItemFormat Digital = new(Values.Digital);

    public static readonly GetProductsByPthProductsItemFormat Physical = new(Values.Physical);

    public static readonly GetProductsByPthProductsItemFormat DigitalAndPhysical = new(
        Values.DigitalAndPhysical
    );

    public GetProductsByPthProductsItemFormat(string value)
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
    public static GetProductsByPthProductsItemFormat FromCustom(string value)
    {
        return new GetProductsByPthProductsItemFormat(value);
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

    public static bool operator ==(GetProductsByPthProductsItemFormat value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GetProductsByPthProductsItemFormat value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GetProductsByPthProductsItemFormat value) => value.Value;

    public static explicit operator GetProductsByPthProductsItemFormat(string value) => new(value);

    internal class GetProductsByPthProductsItemFormatSerializer
        : JsonConverter<GetProductsByPthProductsItemFormat>
    {
        public override GetProductsByPthProductsItemFormat Read(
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
            return new GetProductsByPthProductsItemFormat(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemFormat value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemFormat ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemFormat(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemFormat value,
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
        public const string Digital = "digital";

        public const string Physical = "physical";

        public const string DigitalAndPhysical = "digital-and-physical";
    }
}

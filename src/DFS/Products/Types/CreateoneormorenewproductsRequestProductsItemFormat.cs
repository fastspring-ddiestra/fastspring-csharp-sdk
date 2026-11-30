using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(CreateoneormorenewproductsRequestProductsItemFormat.CreateoneormorenewproductsRequestProductsItemFormatSerializer)
)]
[Serializable]
public readonly record struct CreateoneormorenewproductsRequestProductsItemFormat : IStringEnum
{
    public static readonly CreateoneormorenewproductsRequestProductsItemFormat Digital = new(
        Values.Digital
    );

    public static readonly CreateoneormorenewproductsRequestProductsItemFormat Physical = new(
        Values.Physical
    );

    public static readonly CreateoneormorenewproductsRequestProductsItemFormat DigitalAndPhysical =
        new(Values.DigitalAndPhysical);

    public CreateoneormorenewproductsRequestProductsItemFormat(string value)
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
    public static CreateoneormorenewproductsRequestProductsItemFormat FromCustom(string value)
    {
        return new CreateoneormorenewproductsRequestProductsItemFormat(value);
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
        CreateoneormorenewproductsRequestProductsItemFormat value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        CreateoneormorenewproductsRequestProductsItemFormat value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        CreateoneormorenewproductsRequestProductsItemFormat value
    ) => value.Value;

    public static explicit operator CreateoneormorenewproductsRequestProductsItemFormat(
        string value
    ) => new(value);

    internal class CreateoneormorenewproductsRequestProductsItemFormatSerializer
        : JsonConverter<CreateoneormorenewproductsRequestProductsItemFormat>
    {
        public override CreateoneormorenewproductsRequestProductsItemFormat Read(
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
            return new CreateoneormorenewproductsRequestProductsItemFormat(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateoneormorenewproductsRequestProductsItemFormat value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateoneormorenewproductsRequestProductsItemFormat ReadAsPropertyName(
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
            return new CreateoneormorenewproductsRequestProductsItemFormat(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateoneormorenewproductsRequestProductsItemFormat value,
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

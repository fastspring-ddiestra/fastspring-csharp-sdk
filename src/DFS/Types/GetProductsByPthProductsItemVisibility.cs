using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemVisibility.GetProductsByPthProductsItemVisibilitySerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemVisibility : IStringEnum
{
    public static readonly GetProductsByPthProductsItemVisibility Private = new(Values.Private);

    public static readonly GetProductsByPthProductsItemVisibility Public = new(Values.Public);

    public GetProductsByPthProductsItemVisibility(string value)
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
    public static GetProductsByPthProductsItemVisibility FromCustom(string value)
    {
        return new GetProductsByPthProductsItemVisibility(value);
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

    public static bool operator ==(GetProductsByPthProductsItemVisibility value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GetProductsByPthProductsItemVisibility value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GetProductsByPthProductsItemVisibility value) =>
        value.Value;

    public static explicit operator GetProductsByPthProductsItemVisibility(string value) =>
        new(value);

    internal class GetProductsByPthProductsItemVisibilitySerializer
        : JsonConverter<GetProductsByPthProductsItemVisibility>
    {
        public override GetProductsByPthProductsItemVisibility Read(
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
            return new GetProductsByPthProductsItemVisibility(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemVisibility value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemVisibility ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemVisibility(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemVisibility value,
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
        public const string Private = "private";

        public const string Public = "public";
    }
}

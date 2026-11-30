using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(ResourceErrorResponseResult.ResourceErrorResponseResultSerializer))]
[Serializable]
public readonly record struct ResourceErrorResponseResult : IStringEnum
{
    public static readonly ResourceErrorResponseResult Error = new(Values.Error);

    public ResourceErrorResponseResult(string value)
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
    public static ResourceErrorResponseResult FromCustom(string value)
    {
        return new ResourceErrorResponseResult(value);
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

    public static bool operator ==(ResourceErrorResponseResult value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ResourceErrorResponseResult value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ResourceErrorResponseResult value) => value.Value;

    public static explicit operator ResourceErrorResponseResult(string value) => new(value);

    internal class ResourceErrorResponseResultSerializer
        : JsonConverter<ResourceErrorResponseResult>
    {
        public override ResourceErrorResponseResult Read(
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
            return new ResourceErrorResponseResult(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ResourceErrorResponseResult value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ResourceErrorResponseResult ReadAsPropertyName(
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
            return new ResourceErrorResponseResult(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ResourceErrorResponseResult value,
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
        public const string Error = "error";
    }
}

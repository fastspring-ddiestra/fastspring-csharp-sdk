using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(AddCodesSuccessResponseResult.AddCodesSuccessResponseResultSerializer))]
[Serializable]
public readonly record struct AddCodesSuccessResponseResult : IStringEnum
{
    public static readonly AddCodesSuccessResponseResult Success = new(Values.Success);

    public static readonly AddCodesSuccessResponseResult Error = new(Values.Error);

    public AddCodesSuccessResponseResult(string value)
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
    public static AddCodesSuccessResponseResult FromCustom(string value)
    {
        return new AddCodesSuccessResponseResult(value);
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

    public static bool operator ==(AddCodesSuccessResponseResult value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AddCodesSuccessResponseResult value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AddCodesSuccessResponseResult value) => value.Value;

    public static explicit operator AddCodesSuccessResponseResult(string value) => new(value);

    internal class AddCodesSuccessResponseResultSerializer
        : JsonConverter<AddCodesSuccessResponseResult>
    {
        public override AddCodesSuccessResponseResult Read(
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
            return new AddCodesSuccessResponseResult(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AddCodesSuccessResponseResult value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AddCodesSuccessResponseResult ReadAsPropertyName(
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
            return new AddCodesSuccessResponseResult(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AddCodesSuccessResponseResult value,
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
        public const string Success = "success";

        public const string Error = "error";
    }
}

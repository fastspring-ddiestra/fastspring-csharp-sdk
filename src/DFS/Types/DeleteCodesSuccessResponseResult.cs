using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(DeleteCodesSuccessResponseResult.DeleteCodesSuccessResponseResultSerializer))]
[Serializable]
public readonly record struct DeleteCodesSuccessResponseResult : IStringEnum
{
    public static readonly DeleteCodesSuccessResponseResult Success = new(Values.Success);

    public static readonly DeleteCodesSuccessResponseResult Error = new(Values.Error);

    public DeleteCodesSuccessResponseResult(string value)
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
    public static DeleteCodesSuccessResponseResult FromCustom(string value)
    {
        return new DeleteCodesSuccessResponseResult(value);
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

    public static bool operator ==(DeleteCodesSuccessResponseResult value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DeleteCodesSuccessResponseResult value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DeleteCodesSuccessResponseResult value) => value.Value;

    public static explicit operator DeleteCodesSuccessResponseResult(string value) => new(value);

    internal class DeleteCodesSuccessResponseResultSerializer
        : JsonConverter<DeleteCodesSuccessResponseResult>
    {
        public override DeleteCodesSuccessResponseResult Read(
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
            return new DeleteCodesSuccessResponseResult(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DeleteCodesSuccessResponseResult value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DeleteCodesSuccessResponseResult ReadAsPropertyName(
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
            return new DeleteCodesSuccessResponseResult(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DeleteCodesSuccessResponseResult value,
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

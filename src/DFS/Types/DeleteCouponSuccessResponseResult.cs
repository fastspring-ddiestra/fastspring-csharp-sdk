using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(DeleteCouponSuccessResponseResult.DeleteCouponSuccessResponseResultSerializer)
)]
[Serializable]
public readonly record struct DeleteCouponSuccessResponseResult : IStringEnum
{
    public static readonly DeleteCouponSuccessResponseResult Success = new(Values.Success);

    public static readonly DeleteCouponSuccessResponseResult Error = new(Values.Error);

    public DeleteCouponSuccessResponseResult(string value)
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
    public static DeleteCouponSuccessResponseResult FromCustom(string value)
    {
        return new DeleteCouponSuccessResponseResult(value);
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

    public static bool operator ==(DeleteCouponSuccessResponseResult value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DeleteCouponSuccessResponseResult value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DeleteCouponSuccessResponseResult value) => value.Value;

    public static explicit operator DeleteCouponSuccessResponseResult(string value) => new(value);

    internal class DeleteCouponSuccessResponseResultSerializer
        : JsonConverter<DeleteCouponSuccessResponseResult>
    {
        public override DeleteCouponSuccessResponseResult Read(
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
            return new DeleteCouponSuccessResponseResult(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DeleteCouponSuccessResponseResult value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DeleteCouponSuccessResponseResult ReadAsPropertyName(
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
            return new DeleteCouponSuccessResponseResult(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DeleteCouponSuccessResponseResult value,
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

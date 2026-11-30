using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(RetrieveChargesStatus.RetrieveChargesStatusSerializer))]
[Serializable]
public readonly record struct RetrieveChargesStatus : IStringEnum
{
    public static readonly RetrieveChargesStatus Successful = new(Values.Successful);

    public static readonly RetrieveChargesStatus Failed = new(Values.Failed);

    public RetrieveChargesStatus(string value)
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
    public static RetrieveChargesStatus FromCustom(string value)
    {
        return new RetrieveChargesStatus(value);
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

    public static bool operator ==(RetrieveChargesStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(RetrieveChargesStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(RetrieveChargesStatus value) => value.Value;

    public static explicit operator RetrieveChargesStatus(string value) => new(value);

    internal class RetrieveChargesStatusSerializer : JsonConverter<RetrieveChargesStatus>
    {
        public override RetrieveChargesStatus Read(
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
            return new RetrieveChargesStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RetrieveChargesStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RetrieveChargesStatus ReadAsPropertyName(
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
            return new RetrieveChargesStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RetrieveChargesStatus value,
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
        public const string Successful = "successful";

        public const string Failed = "failed";
    }
}

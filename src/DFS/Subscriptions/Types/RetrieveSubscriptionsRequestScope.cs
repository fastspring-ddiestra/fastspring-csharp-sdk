using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(RetrieveSubscriptionsRequestScope.RetrieveSubscriptionsRequestScopeSerializer)
)]
[Serializable]
public readonly record struct RetrieveSubscriptionsRequestScope : IStringEnum
{
    public static readonly RetrieveSubscriptionsRequestScope All = new(Values.All);

    public static readonly RetrieveSubscriptionsRequestScope Live = new(Values.Live);

    public static readonly RetrieveSubscriptionsRequestScope Test = new(Values.Test);

    public RetrieveSubscriptionsRequestScope(string value)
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
    public static RetrieveSubscriptionsRequestScope FromCustom(string value)
    {
        return new RetrieveSubscriptionsRequestScope(value);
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

    public static bool operator ==(RetrieveSubscriptionsRequestScope value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(RetrieveSubscriptionsRequestScope value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(RetrieveSubscriptionsRequestScope value) => value.Value;

    public static explicit operator RetrieveSubscriptionsRequestScope(string value) => new(value);

    internal class RetrieveSubscriptionsRequestScopeSerializer
        : JsonConverter<RetrieveSubscriptionsRequestScope>
    {
        public override RetrieveSubscriptionsRequestScope Read(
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
            return new RetrieveSubscriptionsRequestScope(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RetrieveSubscriptionsRequestScope value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RetrieveSubscriptionsRequestScope ReadAsPropertyName(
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
            return new RetrieveSubscriptionsRequestScope(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RetrieveSubscriptionsRequestScope value,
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
        public const string All = "all";

        public const string Live = "live";

        public const string Test = "test";
    }
}

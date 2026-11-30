using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(RetrieveSubscriptionsRequestEvent.RetrieveSubscriptionsRequestEventSerializer)
)]
[Serializable]
public readonly record struct RetrieveSubscriptionsRequestEvent : IStringEnum
{
    public static readonly RetrieveSubscriptionsRequestEvent Canceled = new(Values.Canceled);

    public static readonly RetrieveSubscriptionsRequestEvent Charged = new(Values.Charged);

    public static readonly RetrieveSubscriptionsRequestEvent Created = new(Values.Created);

    public static readonly RetrieveSubscriptionsRequestEvent Deactivated = new(Values.Deactivated);

    public static readonly RetrieveSubscriptionsRequestEvent Trialended = new(Values.Trialended);

    public static readonly RetrieveSubscriptionsRequestEvent Trialstarted = new(
        Values.Trialstarted
    );

    public RetrieveSubscriptionsRequestEvent(string value)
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
    public static RetrieveSubscriptionsRequestEvent FromCustom(string value)
    {
        return new RetrieveSubscriptionsRequestEvent(value);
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

    public static bool operator ==(RetrieveSubscriptionsRequestEvent value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(RetrieveSubscriptionsRequestEvent value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(RetrieveSubscriptionsRequestEvent value) => value.Value;

    public static explicit operator RetrieveSubscriptionsRequestEvent(string value) => new(value);

    internal class RetrieveSubscriptionsRequestEventSerializer
        : JsonConverter<RetrieveSubscriptionsRequestEvent>
    {
        public override RetrieveSubscriptionsRequestEvent Read(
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
            return new RetrieveSubscriptionsRequestEvent(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RetrieveSubscriptionsRequestEvent value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RetrieveSubscriptionsRequestEvent ReadAsPropertyName(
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
            return new RetrieveSubscriptionsRequestEvent(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RetrieveSubscriptionsRequestEvent value,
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
        public const string Canceled = "canceled";

        public const string Charged = "charged";

        public const string Created = "created";

        public const string Deactivated = "deactivated";

        public const string Trialended = "trialended";

        public const string Trialstarted = "trialstarted";
    }
}

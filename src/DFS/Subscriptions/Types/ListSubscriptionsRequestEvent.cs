using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(ListSubscriptionsRequestEvent.ListSubscriptionsRequestEventSerializer))]
[Serializable]
public readonly record struct ListSubscriptionsRequestEvent : IStringEnum
{
    public static readonly ListSubscriptionsRequestEvent Canceled = new(Values.Canceled);

    public static readonly ListSubscriptionsRequestEvent Charged = new(Values.Charged);

    public static readonly ListSubscriptionsRequestEvent Created = new(Values.Created);

    public static readonly ListSubscriptionsRequestEvent Deactivated = new(Values.Deactivated);

    public static readonly ListSubscriptionsRequestEvent Trialended = new(Values.Trialended);

    public static readonly ListSubscriptionsRequestEvent Trialstarted = new(Values.Trialstarted);

    public ListSubscriptionsRequestEvent(string value)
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
    public static ListSubscriptionsRequestEvent FromCustom(string value)
    {
        return new ListSubscriptionsRequestEvent(value);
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

    public static bool operator ==(ListSubscriptionsRequestEvent value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ListSubscriptionsRequestEvent value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ListSubscriptionsRequestEvent value) => value.Value;

    public static explicit operator ListSubscriptionsRequestEvent(string value) => new(value);

    internal class ListSubscriptionsRequestEventSerializer
        : JsonConverter<ListSubscriptionsRequestEvent>
    {
        public override ListSubscriptionsRequestEvent Read(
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
            return new ListSubscriptionsRequestEvent(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListSubscriptionsRequestEvent value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListSubscriptionsRequestEvent ReadAsPropertyName(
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
            return new ListSubscriptionsRequestEvent(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListSubscriptionsRequestEvent value,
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

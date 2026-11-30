using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(RetrieveSubscriptionsRequestStatus.RetrieveSubscriptionsRequestStatusSerializer)
)]
[Serializable]
public readonly record struct RetrieveSubscriptionsRequestStatus : IStringEnum
{
    public static readonly RetrieveSubscriptionsRequestStatus Active = new(Values.Active);

    public static readonly RetrieveSubscriptionsRequestStatus Canceled = new(Values.Canceled);

    public static readonly RetrieveSubscriptionsRequestStatus Deactivated = new(Values.Deactivated);

    public static readonly RetrieveSubscriptionsRequestStatus Overdue = new(Values.Overdue);

    public static readonly RetrieveSubscriptionsRequestStatus Trial = new(Values.Trial);

    public RetrieveSubscriptionsRequestStatus(string value)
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
    public static RetrieveSubscriptionsRequestStatus FromCustom(string value)
    {
        return new RetrieveSubscriptionsRequestStatus(value);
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

    public static bool operator ==(RetrieveSubscriptionsRequestStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(RetrieveSubscriptionsRequestStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(RetrieveSubscriptionsRequestStatus value) => value.Value;

    public static explicit operator RetrieveSubscriptionsRequestStatus(string value) => new(value);

    internal class RetrieveSubscriptionsRequestStatusSerializer
        : JsonConverter<RetrieveSubscriptionsRequestStatus>
    {
        public override RetrieveSubscriptionsRequestStatus Read(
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
            return new RetrieveSubscriptionsRequestStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            RetrieveSubscriptionsRequestStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override RetrieveSubscriptionsRequestStatus ReadAsPropertyName(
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
            return new RetrieveSubscriptionsRequestStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            RetrieveSubscriptionsRequestStatus value,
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
        public const string Active = "active";

        public const string Canceled = "canceled";

        public const string Deactivated = "deactivated";

        public const string Overdue = "overdue";

        public const string Trial = "trial";
    }
}

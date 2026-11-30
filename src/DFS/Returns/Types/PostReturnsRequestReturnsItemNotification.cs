using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(PostReturnsRequestReturnsItemNotification.PostReturnsRequestReturnsItemNotificationSerializer)
)]
[Serializable]
public readonly record struct PostReturnsRequestReturnsItemNotification : IStringEnum
{
    public static readonly PostReturnsRequestReturnsItemNotification Original = new(
        Values.Original
    );

    public static readonly PostReturnsRequestReturnsItemNotification None = new(Values.None);

    public PostReturnsRequestReturnsItemNotification(string value)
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
    public static PostReturnsRequestReturnsItemNotification FromCustom(string value)
    {
        return new PostReturnsRequestReturnsItemNotification(value);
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

    public static bool operator ==(
        PostReturnsRequestReturnsItemNotification value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        PostReturnsRequestReturnsItemNotification value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(PostReturnsRequestReturnsItemNotification value) =>
        value.Value;

    public static explicit operator PostReturnsRequestReturnsItemNotification(string value) =>
        new(value);

    internal class PostReturnsRequestReturnsItemNotificationSerializer
        : JsonConverter<PostReturnsRequestReturnsItemNotification>
    {
        public override PostReturnsRequestReturnsItemNotification Read(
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
            return new PostReturnsRequestReturnsItemNotification(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PostReturnsRequestReturnsItemNotification value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PostReturnsRequestReturnsItemNotification ReadAsPropertyName(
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
            return new PostReturnsRequestReturnsItemNotification(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PostReturnsRequestReturnsItemNotification value,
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
        public const string Original = "ORIGINAL";

        public const string None = "NONE";
    }
}

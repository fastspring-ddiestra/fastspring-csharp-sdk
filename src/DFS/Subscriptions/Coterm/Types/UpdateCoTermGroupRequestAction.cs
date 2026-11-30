using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS.Subscriptions;

[JsonConverter(typeof(UpdateCoTermGroupRequestAction.UpdateCoTermGroupRequestActionSerializer))]
[Serializable]
public readonly record struct UpdateCoTermGroupRequestAction : IStringEnum
{
    public static readonly UpdateCoTermGroupRequestAction Add = new(Values.Add);

    public static readonly UpdateCoTermGroupRequestAction Remove = new(Values.Remove);

    public UpdateCoTermGroupRequestAction(string value)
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
    public static UpdateCoTermGroupRequestAction FromCustom(string value)
    {
        return new UpdateCoTermGroupRequestAction(value);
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

    public static bool operator ==(UpdateCoTermGroupRequestAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpdateCoTermGroupRequestAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpdateCoTermGroupRequestAction value) => value.Value;

    public static explicit operator UpdateCoTermGroupRequestAction(string value) => new(value);

    internal class UpdateCoTermGroupRequestActionSerializer
        : JsonConverter<UpdateCoTermGroupRequestAction>
    {
        public override UpdateCoTermGroupRequestAction Read(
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
            return new UpdateCoTermGroupRequestAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateCoTermGroupRequestAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateCoTermGroupRequestAction ReadAsPropertyName(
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
            return new UpdateCoTermGroupRequestAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateCoTermGroupRequestAction value,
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
        public const string Add = "ADD";

        public const string Remove = "REMOVE";
    }
}

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior.GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0BehaviorSerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior
    : IStringEnum
{
    public static readonly GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior Current =
        new(Values.Current);

    public static readonly GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior PreferExplicit =
        new(Values.PreferExplicit);

    public GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior(string value)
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
    public static GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior FromCustom(
        string value
    )
    {
        return new GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior(value);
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
        GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior value
    ) => value.Value;

    public static explicit operator GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior(
        string value
    ) => new(value);

    internal class GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0BehaviorSerializer
        : JsonConverter<GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior>
    {
        public override GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior Read(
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
            return new GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Behavior value,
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
        public const string Current = "CURRENT";

        public const string PreferExplicit = "PREFER_EXPLICIT";
    }
}

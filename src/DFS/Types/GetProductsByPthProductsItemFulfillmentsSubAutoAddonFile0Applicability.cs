using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability.GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0ApplicabilitySerializer)
)]
[Serializable]
public readonly record struct GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability
    : IStringEnum
{
    public static readonly GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability Always =
        new(Values.Always);

    public static readonly GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability Base =
        new(Values.Base);

    public static readonly GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability Configuration =
        new(Values.Configuration);

    public static readonly GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability RebillOnly =
        new(Values.RebillOnly);

    public static readonly GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability NonRebillOnly =
        new(Values.NonRebillOnly);

    public GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability(string value)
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
    public static GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability FromCustom(
        string value
    )
    {
        return new GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability(value);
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
        GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability value
    ) => value.Value;

    public static explicit operator GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability(
        string value
    ) => new(value);

    internal class GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0ApplicabilitySerializer
        : JsonConverter<GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability>
    {
        public override GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability Read(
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
            return new GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability ReadAsPropertyName(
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
            return new GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetProductsByPthProductsItemFulfillmentsSubAutoAddonFile0Applicability value,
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
        public const string Always = "ALWAYS";

        public const string Base = "BASE";

        public const string Configuration = "CONFIGURATION";

        public const string RebillOnly = "REBILL_ONLY";

        public const string NonRebillOnly = "NON_REBILL_ONLY";
    }
}

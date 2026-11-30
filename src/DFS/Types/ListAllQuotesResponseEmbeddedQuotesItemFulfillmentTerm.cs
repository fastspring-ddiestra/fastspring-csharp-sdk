using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm.ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTermSerializer)
)]
[Serializable]
public readonly record struct ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm : IStringEnum
{
    public static readonly ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm OnPayment = new(
        Values.OnPayment
    );

    public static readonly ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm OnQuoteAcceptance =
        new(Values.OnQuoteAcceptance);

    public ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm(string value)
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
    public static ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm FromCustom(string value)
    {
        return new ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm(value);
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
        ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm value
    ) => value.Value;

    public static explicit operator ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm(
        string value
    ) => new(value);

    internal class ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTermSerializer
        : JsonConverter<ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm>
    {
        public override ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm Read(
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
            return new ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm ReadAsPropertyName(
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
            return new ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListAllQuotesResponseEmbeddedQuotesItemFulfillmentTerm value,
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
        public const string OnPayment = "ON_PAYMENT";

        public const string OnQuoteAcceptance = "ON_QUOTE_ACCEPTANCE";
    }
}

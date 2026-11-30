using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(
    typeof(PostReturnsRequestReturnsItemReason.PostReturnsRequestReturnsItemReasonSerializer)
)]
[Serializable]
public readonly record struct PostReturnsRequestReturnsItemReason : IStringEnum
{
    public static readonly PostReturnsRequestReturnsItemReason CompatibilityIssue = new(
        Values.CompatibilityIssue
    );

    public static readonly PostReturnsRequestReturnsItemReason Discount = new(Values.Discount);

    public static readonly PostReturnsRequestReturnsItemReason DuplicateOrder = new(
        Values.DuplicateOrder
    );

    public static readonly PostReturnsRequestReturnsItemReason Fraud = new(Values.Fraud);

    public static readonly PostReturnsRequestReturnsItemReason OrderError = new(Values.OrderError);

    public static readonly PostReturnsRequestReturnsItemReason ProductDifference = new(
        Values.ProductDifference
    );

    public static readonly PostReturnsRequestReturnsItemReason ProductNotReceived = new(
        Values.ProductNotReceived
    );

    public static readonly PostReturnsRequestReturnsItemReason TaxRefund = new(Values.TaxRefund);

    public static readonly PostReturnsRequestReturnsItemReason Other = new(Values.Other);

    public static readonly PostReturnsRequestReturnsItemReason None = new(Values.None);

    public PostReturnsRequestReturnsItemReason(string value)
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
    public static PostReturnsRequestReturnsItemReason FromCustom(string value)
    {
        return new PostReturnsRequestReturnsItemReason(value);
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

    public static bool operator ==(PostReturnsRequestReturnsItemReason value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PostReturnsRequestReturnsItemReason value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PostReturnsRequestReturnsItemReason value) =>
        value.Value;

    public static explicit operator PostReturnsRequestReturnsItemReason(string value) => new(value);

    internal class PostReturnsRequestReturnsItemReasonSerializer
        : JsonConverter<PostReturnsRequestReturnsItemReason>
    {
        public override PostReturnsRequestReturnsItemReason Read(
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
            return new PostReturnsRequestReturnsItemReason(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PostReturnsRequestReturnsItemReason value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PostReturnsRequestReturnsItemReason ReadAsPropertyName(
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
            return new PostReturnsRequestReturnsItemReason(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PostReturnsRequestReturnsItemReason value,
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
        public const string CompatibilityIssue = "COMPATIBILITY_ISSUE";

        public const string Discount = "DISCOUNT";

        public const string DuplicateOrder = "DUPLICATE_ORDER";

        public const string Fraud = "FRAUD";

        public const string OrderError = "ORDER_ERROR";

        public const string ProductDifference = "PRODUCT_DIFFERENCE";

        public const string ProductNotReceived = "PRODUCT_NOT_RECEIVED";

        public const string TaxRefund = "TAX_REFUND";

        public const string Other = "OTHER";

        public const string None = "NONE";
    }
}

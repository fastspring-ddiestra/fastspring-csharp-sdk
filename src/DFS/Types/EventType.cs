using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(EventType.EventTypeSerializer))]
[Serializable]
public readonly record struct EventType : IStringEnum
{
    public static readonly EventType AccountCreated = new(Values.AccountCreated);

    public static readonly EventType AccountUpdated = new(Values.AccountUpdated);

    public static readonly EventType FulfillmentCreated = new(Values.FulfillmentCreated);

    public static readonly EventType MailingListEntryUpdated = new(Values.MailingListEntryUpdated);

    public static readonly EventType OrderApprovalPending = new(Values.OrderApprovalPending);

    public static readonly EventType OrderCanceled = new(Values.OrderCanceled);

    public static readonly EventType OrderChargeCompleted = new(Values.OrderChargeCompleted);

    public static readonly EventType OrderCompleted = new(Values.OrderCompleted);

    public static readonly EventType OrderFailed = new(Values.OrderFailed);

    public static readonly EventType OrderPaymentPending = new(Values.OrderPaymentPending);

    public static readonly EventType OrderReferenceCreated = new(Values.OrderReferenceCreated);

    public static readonly EventType PayoutEntryCreated = new(Values.PayoutEntryCreated);

    public static readonly EventType ReturnCreated = new(Values.ReturnCreated);

    public static readonly EventType SubscriptionActivated = new(Values.SubscriptionActivated);

    public static readonly EventType SubscriptionCanceled = new(Values.SubscriptionCanceled);

    public static readonly EventType SubscriptionChargeCompleted = new(
        Values.SubscriptionChargeCompleted
    );

    public static readonly EventType SubscriptionChargeFailed = new(
        Values.SubscriptionChargeFailed
    );

    public static readonly EventType SubscriptionDeactivated = new(Values.SubscriptionDeactivated);

    public static readonly EventType SubscriptionPaymentOverdue = new(
        Values.SubscriptionPaymentOverdue
    );

    public static readonly EventType SubscriptionPaymentReminder = new(
        Values.SubscriptionPaymentReminder
    );

    public static readonly EventType SubscriptionTrialReminder = new(
        Values.SubscriptionTrialReminder
    );

    public static readonly EventType SubscriptionUpdated = new(Values.SubscriptionUpdated);

    public static readonly EventType SubscriptionUncanceled = new(Values.SubscriptionUncanceled);

    public static readonly EventType SubscriptionPaused = new(Values.SubscriptionPaused);

    public static readonly EventType SubscriptionResumed = new(Values.SubscriptionResumed);

    public static readonly EventType TaxIdValidationCompleted = new(
        Values.TaxIdValidationCompleted
    );

    public static readonly EventType InvoiceCreated = new(Values.InvoiceCreated);

    public static readonly EventType InvoiceStatusChanged = new(Values.InvoiceStatusChanged);

    public static readonly EventType QuoteCreated = new(Values.QuoteCreated);

    public static readonly EventType QuoteCompleted = new(Values.QuoteCompleted);

    public static readonly EventType QuoteCanceled = new(Values.QuoteCanceled);

    public static readonly EventType QuoteExpired = new(Values.QuoteExpired);

    public static readonly EventType QuoteStatusChanged = new(Values.QuoteStatusChanged);

    public static readonly EventType QuoteUpdated = new(Values.QuoteUpdated);

    public EventType(string value)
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
    public static EventType FromCustom(string value)
    {
        return new EventType(value);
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

    public static bool operator ==(EventType value1, string value2) => value1.Value.Equals(value2);

    public static bool operator !=(EventType value1, string value2) => !value1.Value.Equals(value2);

    public static explicit operator string(EventType value) => value.Value;

    public static explicit operator EventType(string value) => new(value);

    internal class EventTypeSerializer : JsonConverter<EventType>
    {
        public override EventType Read(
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
            return new EventType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventType ReadAsPropertyName(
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
            return new EventType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventType value,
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
        public const string AccountCreated = "account.created";

        public const string AccountUpdated = "account.updated";

        public const string FulfillmentCreated = "fulfillment.created";

        public const string MailingListEntryUpdated = "mailingListEntry.updated";

        public const string OrderApprovalPending = "order.approval.pending";

        public const string OrderCanceled = "order.canceled";

        public const string OrderChargeCompleted = "order.charge.completed";

        public const string OrderCompleted = "order.completed";

        public const string OrderFailed = "order.failed";

        public const string OrderPaymentPending = "order.payment.pending";

        public const string OrderReferenceCreated = "order.reference.created";

        public const string PayoutEntryCreated = "payoutEntry.created";

        public const string ReturnCreated = "return.created";

        public const string SubscriptionActivated = "subscription.activated";

        public const string SubscriptionCanceled = "subscription.canceled";

        public const string SubscriptionChargeCompleted = "subscription.charge.completed";

        public const string SubscriptionChargeFailed = "subscription.charge.failed";

        public const string SubscriptionDeactivated = "subscription.deactivated";

        public const string SubscriptionPaymentOverdue = "subscription.payment.overdue";

        public const string SubscriptionPaymentReminder = "subscription.payment.reminder";

        public const string SubscriptionTrialReminder = "subscription.trial.reminder";

        public const string SubscriptionUpdated = "subscription.updated";

        public const string SubscriptionUncanceled = "subscription.uncanceled";

        public const string SubscriptionPaused = "subscription.paused";

        public const string SubscriptionResumed = "subscription.resumed";

        public const string TaxIdValidationCompleted = "taxId.validation.completed";

        public const string InvoiceCreated = "invoice.created";

        public const string InvoiceStatusChanged = "invoice.statusChanged";

        public const string QuoteCreated = "quote.created";

        public const string QuoteCompleted = "quote.completed";

        public const string QuoteCanceled = "quote.canceled";

        public const string QuoteExpired = "quote.expired";

        public const string QuoteStatusChanged = "quote.statusChanged";

        public const string QuoteUpdated = "quote.updated";
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the registry record.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRegistryRecordSummary>))]
public sealed class StatusRegistryRecordSummary : OpenStringEnum<StatusRegistryRecordSummary>
{
    private StatusRegistryRecordSummary(string value) : base(value)
    {
    }

    public static readonly StatusRegistryRecordSummary Draft = new("DRAFT");

    public static readonly StatusRegistryRecordSummary PendingApproval = new("PENDING_APPROVAL");

    public static readonly StatusRegistryRecordSummary Approved = new("APPROVED");

    public static readonly StatusRegistryRecordSummary Rejected = new("REJECTED");

    public static readonly StatusRegistryRecordSummary Deprecated = new("DEPRECATED");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onPendingApproval,
        Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<TResult> onDeprecated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == PendingApproval => onPendingApproval(),
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ when this == Deprecated => onDeprecated(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onPendingApproval,
        Action onApproved,
        Action onRejected,
        Action onDeprecated,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == PendingApproval) onPendingApproval();
        else if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else if (this == Deprecated) onDeprecated();
        else otherwise(Value);
    }
}

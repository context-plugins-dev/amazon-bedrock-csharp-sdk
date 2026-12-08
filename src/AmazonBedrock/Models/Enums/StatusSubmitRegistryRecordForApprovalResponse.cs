using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The resulting status of the registry record after submission.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSubmitRegistryRecordForApprovalResponse>))]
public sealed class StatusSubmitRegistryRecordForApprovalResponse : OpenStringEnum<StatusSubmitRegistryRecordForApprovalResponse>
{
    private StatusSubmitRegistryRecordForApprovalResponse(string value) : base(value)
    {
    }

    public static readonly StatusSubmitRegistryRecordForApprovalResponse Draft = new("DRAFT");

    public static readonly StatusSubmitRegistryRecordForApprovalResponse PendingApproval = new("PENDING_APPROVAL");

    public static readonly StatusSubmitRegistryRecordForApprovalResponse Approved = new("APPROVED");

    public static readonly StatusSubmitRegistryRecordForApprovalResponse Rejected = new("REJECTED");

    public static readonly StatusSubmitRegistryRecordForApprovalResponse Deprecated = new("DEPRECATED");

    public static readonly StatusSubmitRegistryRecordForApprovalResponse Creating = new("CREATING");

    public static readonly StatusSubmitRegistryRecordForApprovalResponse Updating = new("UPDATING");

    public static readonly StatusSubmitRegistryRecordForApprovalResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusSubmitRegistryRecordForApprovalResponse UpdateFailed = new("UPDATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onPendingApproval,
        Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<TResult> onDeprecated,
        Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == PendingApproval => onPendingApproval(),
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ when this == Deprecated => onDeprecated(),
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onPendingApproval,
        Action onApproved,
        Action onRejected,
        Action onDeprecated,
        Action onCreating,
        Action onUpdating,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == PendingApproval) onPendingApproval();
        else if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else if (this == Deprecated) onDeprecated();
        else if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the knowledge base.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusKnowledgeBaseSummary>))]
public sealed class StatusKnowledgeBaseSummary : OpenStringEnum<StatusKnowledgeBaseSummary>
{
    private StatusKnowledgeBaseSummary(string value) : base(value)
    {
    }

    public static readonly StatusKnowledgeBaseSummary Creating = new("CREATING");

    public static readonly StatusKnowledgeBaseSummary Active = new("ACTIVE");

    public static readonly StatusKnowledgeBaseSummary Deleting = new("DELETING");

    public static readonly StatusKnowledgeBaseSummary Updating = new("UPDATING");

    public static readonly StatusKnowledgeBaseSummary Failed = new("FAILED");

    public static readonly StatusKnowledgeBaseSummary DeleteUnsuccessful = new("DELETE_UNSUCCESSFUL");

    public static readonly StatusKnowledgeBaseSummary UpdateUnsuccessful = new("UPDATE_UNSUCCESSFUL");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onUpdating,
        Func<TResult> onFailed,
        Func<TResult> onDeleteUnsuccessful,
        Func<TResult> onUpdateUnsuccessful,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Updating => onUpdating(),
            _ when this == Failed => onFailed(),
            _ when this == DeleteUnsuccessful => onDeleteUnsuccessful(),
            _ when this == UpdateUnsuccessful => onUpdateUnsuccessful(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onDeleting,
        Action onUpdating,
        Action onFailed,
        Action onDeleteUnsuccessful,
        Action onUpdateUnsuccessful,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Updating) onUpdating();
        else if (this == Failed) onFailed();
        else if (this == DeleteUnsuccessful) onDeleteUnsuccessful();
        else if (this == UpdateUnsuccessful) onUpdateUnsuccessful();
        else otherwise(Value);
    }
}

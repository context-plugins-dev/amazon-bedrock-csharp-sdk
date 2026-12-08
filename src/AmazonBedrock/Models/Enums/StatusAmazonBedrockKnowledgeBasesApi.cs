using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the knowledge base. The following statuses are possible: CREATING – The knowledge base is being created. ACTIVE – The knowledge base is ready to be queried. DELETING – The knowledge base is being deleted. UPDATING – The knowledge base is being updated. FAILED – The knowledge base API operation failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockKnowledgeBasesApi>))]
public sealed class StatusAmazonBedrockKnowledgeBasesApi : OpenStringEnum<StatusAmazonBedrockKnowledgeBasesApi>
{
    private StatusAmazonBedrockKnowledgeBasesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockKnowledgeBasesApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockKnowledgeBasesApi Active = new("ACTIVE");

    public static readonly StatusAmazonBedrockKnowledgeBasesApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockKnowledgeBasesApi Updating = new("UPDATING");

    public static readonly StatusAmazonBedrockKnowledgeBasesApi Failed = new("FAILED");

    public static readonly StatusAmazonBedrockKnowledgeBasesApi DeleteUnsuccessful = new("DELETE_UNSUCCESSFUL");

    public static readonly StatusAmazonBedrockKnowledgeBasesApi UpdateUnsuccessful = new("UPDATE_UNSUCCESSFUL");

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

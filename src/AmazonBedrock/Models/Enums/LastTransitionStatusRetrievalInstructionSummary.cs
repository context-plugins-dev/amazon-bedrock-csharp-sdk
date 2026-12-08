using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The outcome or in-progress state of the most recent create or update of the retrieval instruction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LastTransitionStatusRetrievalInstructionSummary>))]
public sealed class LastTransitionStatusRetrievalInstructionSummary : OpenStringEnum<LastTransitionStatusRetrievalInstructionSummary>
{
    private LastTransitionStatusRetrievalInstructionSummary(string value) : base(value)
    {
    }

    public static readonly LastTransitionStatusRetrievalInstructionSummary Creating = new("CREATING");

    public static readonly LastTransitionStatusRetrievalInstructionSummary Updating = new("UPDATING");

    public static readonly LastTransitionStatusRetrievalInstructionSummary CreateSuccessful = new("CREATE_SUCCESSFUL");

    public static readonly LastTransitionStatusRetrievalInstructionSummary CreateFailed = new("CREATE_FAILED");

    public static readonly LastTransitionStatusRetrievalInstructionSummary UpdateSuccessful = new("UPDATE_SUCCESSFUL");

    public static readonly LastTransitionStatusRetrievalInstructionSummary UpdateFailed = new("UPDATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onCreateSuccessful,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateSuccessful,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == CreateSuccessful => onCreateSuccessful(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateSuccessful => onUpdateSuccessful(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onCreateSuccessful,
        Action onCreateFailed,
        Action onUpdateSuccessful,
        Action onUpdateFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == CreateSuccessful) onCreateSuccessful();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateSuccessful) onUpdateSuccessful();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}

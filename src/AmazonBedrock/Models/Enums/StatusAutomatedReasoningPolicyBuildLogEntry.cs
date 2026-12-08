using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the build step (e.g., SUCCESS, FAILED, IN_PROGRESS).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAutomatedReasoningPolicyBuildLogEntry>))]
public sealed class StatusAutomatedReasoningPolicyBuildLogEntry : OpenStringEnum<StatusAutomatedReasoningPolicyBuildLogEntry>
{
    private StatusAutomatedReasoningPolicyBuildLogEntry(string value) : base(value)
    {
    }

    public static readonly StatusAutomatedReasoningPolicyBuildLogEntry Applied = new("APPLIED");

    public static readonly StatusAutomatedReasoningPolicyBuildLogEntry Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onApplied, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Applied => onApplied(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplied, Action onFailed, Action<string> otherwise)
    {
        if (this == Applied) onApplied();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

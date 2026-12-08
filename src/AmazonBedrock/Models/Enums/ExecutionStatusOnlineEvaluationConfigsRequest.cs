using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The updated execution status to enable or disable the online evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionStatusOnlineEvaluationConfigsRequest>))]
public sealed class ExecutionStatusOnlineEvaluationConfigsRequest : OpenStringEnum<ExecutionStatusOnlineEvaluationConfigsRequest>
{
    private ExecutionStatusOnlineEvaluationConfigsRequest(string value) : base(value)
    {
    }

    public static readonly ExecutionStatusOnlineEvaluationConfigsRequest Enabled = new("ENABLED");

    public static readonly ExecutionStatusOnlineEvaluationConfigsRequest Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}

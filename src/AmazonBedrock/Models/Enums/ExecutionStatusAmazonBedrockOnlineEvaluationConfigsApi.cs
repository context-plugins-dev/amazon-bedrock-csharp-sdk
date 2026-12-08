using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The execution status indicating whether the online evaluation is currently running.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionStatusAmazonBedrockOnlineEvaluationConfigsApi>))]
public sealed class ExecutionStatusAmazonBedrockOnlineEvaluationConfigsApi : OpenStringEnum<ExecutionStatusAmazonBedrockOnlineEvaluationConfigsApi>
{
    private ExecutionStatusAmazonBedrockOnlineEvaluationConfigsApi(string value) : base(value)
    {
    }

    public static readonly ExecutionStatusAmazonBedrockOnlineEvaluationConfigsApi Enabled = new("ENABLED");

    public static readonly ExecutionStatusAmazonBedrockOnlineEvaluationConfigsApi Disabled = new("DISABLED");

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

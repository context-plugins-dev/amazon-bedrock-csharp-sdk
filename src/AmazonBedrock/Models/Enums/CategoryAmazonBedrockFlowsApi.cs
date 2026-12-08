using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies how input data flows between iterations in a DoWhile loop. LoopCondition - Controls whether the loop continues by evaluating condition expressions against the input data. Use this category to define the condition that determines if the loop should continue. ReturnValueToLoopStart - Defines data to pass back to the start of the loop's next iteration. Use this category for variables that you want to update for each loop iteration. ExitLoop - Defines the value that's available once the loop ends. Use this category to expose loop results to nodes outside the loop.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CategoryAmazonBedrockFlowsApi>))]
public sealed class CategoryAmazonBedrockFlowsApi : OpenStringEnum<CategoryAmazonBedrockFlowsApi>
{
    private CategoryAmazonBedrockFlowsApi(string value) : base(value)
    {
    }

    public static readonly CategoryAmazonBedrockFlowsApi LoopCondition = new("LoopCondition");

    public static readonly CategoryAmazonBedrockFlowsApi ReturnValueToLoopStart = new("ReturnValueToLoopStart");

    public static readonly CategoryAmazonBedrockFlowsApi ExitLoop = new("ExitLoop");

    public TResult Match<TResult>(Func<TResult> onLoopCondition,
        Func<TResult> onReturnValueToLoopStart,
        Func<TResult> onExitLoop,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LoopCondition => onLoopCondition(),
            _ when this == ReturnValueToLoopStart => onReturnValueToLoopStart(),
            _ when this == ExitLoop => onExitLoop(),
            _ => otherwise(Value)
        };

    public void Match(Action onLoopCondition,
        Action onReturnValueToLoopStart,
        Action onExitLoop,
        Action<string> otherwise)
    {
        if (this == LoopCondition) onLoopCondition();
        else if (this == ReturnValueToLoopStart) onReturnValueToLoopStart();
        else if (this == ExitLoop) onExitLoop();
        else otherwise(Value);
    }
}

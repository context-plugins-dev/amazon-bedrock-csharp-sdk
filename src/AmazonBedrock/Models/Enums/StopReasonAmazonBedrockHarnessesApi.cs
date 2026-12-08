using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The reason the agent stopped generating.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StopReasonAmazonBedrockHarnessesApi>))]
public sealed class StopReasonAmazonBedrockHarnessesApi : OpenStringEnum<StopReasonAmazonBedrockHarnessesApi>
{
    private StopReasonAmazonBedrockHarnessesApi(string value) : base(value)
    {
    }

    public static readonly StopReasonAmazonBedrockHarnessesApi EndTurn = new("end_turn");

    public static readonly StopReasonAmazonBedrockHarnessesApi ToolUse = new("tool_use");

    public static readonly StopReasonAmazonBedrockHarnessesApi ToolResult = new("tool_result");

    public static readonly StopReasonAmazonBedrockHarnessesApi MaxTokens = new("max_tokens");

    public static readonly StopReasonAmazonBedrockHarnessesApi StopSequence = new("stop_sequence");

    public static readonly StopReasonAmazonBedrockHarnessesApi ContentFiltered = new("content_filtered");

    public static readonly StopReasonAmazonBedrockHarnessesApi MalformedModelOutput = new("malformed_model_output");

    public static readonly StopReasonAmazonBedrockHarnessesApi MalformedToolUse = new("malformed_tool_use");

    public static readonly StopReasonAmazonBedrockHarnessesApi Interrupted = new("interrupted");

    public static readonly StopReasonAmazonBedrockHarnessesApi PartialTurn = new("partial_turn");

    public static readonly StopReasonAmazonBedrockHarnessesApi ModelContextWindowExceeded = new(
        "model_context_window_exceeded");

    public static readonly StopReasonAmazonBedrockHarnessesApi MaxIterationsExceeded = new("max_iterations_exceeded");

    public static readonly StopReasonAmazonBedrockHarnessesApi MaxOutputTokensExceeded = new(
        "max_output_tokens_exceeded");

    public static readonly StopReasonAmazonBedrockHarnessesApi TimeoutExceeded = new("timeout_exceeded");

    public static readonly StopReasonAmazonBedrockHarnessesApi HookStopped = new("hook_stopped");

    public TResult Match<TResult>(Func<TResult> onEndTurn,
        Func<TResult> onToolUse,
        Func<TResult> onToolResult,
        Func<TResult> onMaxTokens,
        Func<TResult> onStopSequence,
        Func<TResult> onContentFiltered,
        Func<TResult> onMalformedModelOutput,
        Func<TResult> onMalformedToolUse,
        Func<TResult> onInterrupted,
        Func<TResult> onPartialTurn,
        Func<TResult> onModelContextWindowExceeded,
        Func<TResult> onMaxIterationsExceeded,
        Func<TResult> onMaxOutputTokensExceeded,
        Func<TResult> onTimeoutExceeded,
        Func<TResult> onHookStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EndTurn => onEndTurn(),
            _ when this == ToolUse => onToolUse(),
            _ when this == ToolResult => onToolResult(),
            _ when this == MaxTokens => onMaxTokens(),
            _ when this == StopSequence => onStopSequence(),
            _ when this == ContentFiltered => onContentFiltered(),
            _ when this == MalformedModelOutput => onMalformedModelOutput(),
            _ when this == MalformedToolUse => onMalformedToolUse(),
            _ when this == Interrupted => onInterrupted(),
            _ when this == PartialTurn => onPartialTurn(),
            _ when this == ModelContextWindowExceeded => onModelContextWindowExceeded(),
            _ when this == MaxIterationsExceeded => onMaxIterationsExceeded(),
            _ when this == MaxOutputTokensExceeded => onMaxOutputTokensExceeded(),
            _ when this == TimeoutExceeded => onTimeoutExceeded(),
            _ when this == HookStopped => onHookStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onEndTurn,
        Action onToolUse,
        Action onToolResult,
        Action onMaxTokens,
        Action onStopSequence,
        Action onContentFiltered,
        Action onMalformedModelOutput,
        Action onMalformedToolUse,
        Action onInterrupted,
        Action onPartialTurn,
        Action onModelContextWindowExceeded,
        Action onMaxIterationsExceeded,
        Action onMaxOutputTokensExceeded,
        Action onTimeoutExceeded,
        Action onHookStopped,
        Action<string> otherwise)
    {
        if (this == EndTurn) onEndTurn();
        else if (this == ToolUse) onToolUse();
        else if (this == ToolResult) onToolResult();
        else if (this == MaxTokens) onMaxTokens();
        else if (this == StopSequence) onStopSequence();
        else if (this == ContentFiltered) onContentFiltered();
        else if (this == MalformedModelOutput) onMalformedModelOutput();
        else if (this == MalformedToolUse) onMalformedToolUse();
        else if (this == Interrupted) onInterrupted();
        else if (this == PartialTurn) onPartialTurn();
        else if (this == ModelContextWindowExceeded) onModelContextWindowExceeded();
        else if (this == MaxIterationsExceeded) onMaxIterationsExceeded();
        else if (this == MaxOutputTokensExceeded) onMaxOutputTokensExceeded();
        else if (this == TimeoutExceeded) onTimeoutExceeded();
        else if (this == HookStopped) onHookStopped();
        else otherwise(Value);
    }
}

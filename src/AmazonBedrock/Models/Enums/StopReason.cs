using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The reason why the model stopped generating output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StopReason>))]
public sealed class StopReason : OpenStringEnum<StopReason>
{
    private StopReason(string value) : base(value)
    {
    }

    public static readonly StopReason EndTurn = new("end_turn");

    public static readonly StopReason ToolUse = new("tool_use");

    public static readonly StopReason MaxTokens = new("max_tokens");

    public static readonly StopReason StopSequence = new("stop_sequence");

    public static readonly StopReason GuardrailIntervened = new("guardrail_intervened");

    public static readonly StopReason ContentFiltered = new("content_filtered");

    public static readonly StopReason MalformedModelOutput = new("malformed_model_output");

    public static readonly StopReason MalformedToolUse = new("malformed_tool_use");

    public static readonly StopReason ModelContextWindowExceeded = new("model_context_window_exceeded");

    public TResult Match<TResult>(Func<TResult> onEndTurn,
        Func<TResult> onToolUse,
        Func<TResult> onMaxTokens,
        Func<TResult> onStopSequence,
        Func<TResult> onGuardrailIntervened,
        Func<TResult> onContentFiltered,
        Func<TResult> onMalformedModelOutput,
        Func<TResult> onMalformedToolUse,
        Func<TResult> onModelContextWindowExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EndTurn => onEndTurn(),
            _ when this == ToolUse => onToolUse(),
            _ when this == MaxTokens => onMaxTokens(),
            _ when this == StopSequence => onStopSequence(),
            _ when this == GuardrailIntervened => onGuardrailIntervened(),
            _ when this == ContentFiltered => onContentFiltered(),
            _ when this == MalformedModelOutput => onMalformedModelOutput(),
            _ when this == MalformedToolUse => onMalformedToolUse(),
            _ when this == ModelContextWindowExceeded => onModelContextWindowExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onEndTurn,
        Action onToolUse,
        Action onMaxTokens,
        Action onStopSequence,
        Action onGuardrailIntervened,
        Action onContentFiltered,
        Action onMalformedModelOutput,
        Action onMalformedToolUse,
        Action onModelContextWindowExceeded,
        Action<string> otherwise)
    {
        if (this == EndTurn) onEndTurn();
        else if (this == ToolUse) onToolUse();
        else if (this == MaxTokens) onMaxTokens();
        else if (this == StopSequence) onStopSequence();
        else if (this == GuardrailIntervened) onGuardrailIntervened();
        else if (this == ContentFiltered) onContentFiltered();
        else if (this == MalformedModelOutput) onMalformedModelOutput();
        else if (this == MalformedToolUse) onMalformedToolUse();
        else if (this == ModelContextWindowExceeded) onModelContextWindowExceeded();
        else otherwise(Value);
    }
}

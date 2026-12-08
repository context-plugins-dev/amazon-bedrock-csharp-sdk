using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The evaluation level that determines the scope of evaluation. Valid values are TOOL_CALL for individual tool invocations, TRACE for single request-response interactions, or SESSION for entire conversation sessions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LevelEvaluatorsCreateRequest>))]
public sealed class LevelEvaluatorsCreateRequest : OpenStringEnum<LevelEvaluatorsCreateRequest>
{
    private LevelEvaluatorsCreateRequest(string value) : base(value)
    {
    }

    public static readonly LevelEvaluatorsCreateRequest ToolCall = new("TOOL_CALL");

    public static readonly LevelEvaluatorsCreateRequest Trace = new("TRACE");

    public static readonly LevelEvaluatorsCreateRequest Session = new("SESSION");

    public TResult Match<TResult>(Func<TResult> onToolCall,
        Func<TResult> onTrace,
        Func<TResult> onSession,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ToolCall => onToolCall(),
            _ when this == Trace => onTrace(),
            _ when this == Session => onSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onToolCall, Action onTrace, Action onSession, Action<string> otherwise)
    {
        if (this == ToolCall) onToolCall();
        else if (this == Trace) onTrace();
        else if (this == Session) onSession();
        else otherwise(Value);
    }
}

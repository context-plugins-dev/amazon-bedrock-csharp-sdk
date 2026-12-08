using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The updated evaluation level (TOOL_CALL, TRACE, or SESSION) that determines the scope of evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LevelEvaluatorsRequest>))]
public sealed class LevelEvaluatorsRequest : OpenStringEnum<LevelEvaluatorsRequest>
{
    private LevelEvaluatorsRequest(string value) : base(value)
    {
    }

    public static readonly LevelEvaluatorsRequest ToolCall = new("TOOL_CALL");

    public static readonly LevelEvaluatorsRequest Trace = new("TRACE");

    public static readonly LevelEvaluatorsRequest Session = new("SESSION");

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

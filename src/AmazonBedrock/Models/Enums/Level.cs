using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The evaluation level (TOOL_CALL, TRACE, or SESSION) that determines the scope of evaluation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Level>))]
public sealed class Level : OpenStringEnum<Level>
{
    private Level(string value) : base(value)
    {
    }

    public static readonly Level ToolCall = new("TOOL_CALL");

    public static readonly Level Trace = new("TRACE");

    public static readonly Level Session = new("SESSION");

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

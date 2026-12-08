using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of lifecycle hook event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeHarnessHookEvent>))]
public sealed class TypeHarnessHookEvent : OpenStringEnum<TypeHarnessHookEvent>
{
    private TypeHarnessHookEvent(string value) : base(value)
    {
    }

    public static readonly TypeHarnessHookEvent BeforeToolCall = new("before_tool_call");

    public static readonly TypeHarnessHookEvent AfterToolCall = new("after_tool_call");

    public static readonly TypeHarnessHookEvent BeforeInvocation = new("before_invocation");

    public static readonly TypeHarnessHookEvent AfterInvocation = new("after_invocation");

    public TResult Match<TResult>(Func<TResult> onBeforeToolCall,
        Func<TResult> onAfterToolCall,
        Func<TResult> onBeforeInvocation,
        Func<TResult> onAfterInvocation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BeforeToolCall => onBeforeToolCall(),
            _ when this == AfterToolCall => onAfterToolCall(),
            _ when this == BeforeInvocation => onBeforeInvocation(),
            _ when this == AfterInvocation => onAfterInvocation(),
            _ => otherwise(Value)
        };

    public void Match(Action onBeforeToolCall,
        Action onAfterToolCall,
        Action onBeforeInvocation,
        Action onAfterInvocation,
        Action<string> otherwise)
    {
        if (this == BeforeToolCall) onBeforeToolCall();
        else if (this == AfterToolCall) onAfterToolCall();
        else if (this == BeforeInvocation) onBeforeInvocation();
        else if (this == AfterInvocation) onAfterInvocation();
        else otherwise(Value);
    }
}

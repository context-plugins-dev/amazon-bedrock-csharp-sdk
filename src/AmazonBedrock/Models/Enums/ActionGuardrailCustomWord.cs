using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action for the custom word.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailCustomWord>))]
public sealed class ActionGuardrailCustomWord : OpenStringEnum<ActionGuardrailCustomWord>
{
    private ActionGuardrailCustomWord(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailCustomWord Blocked = new("BLOCKED");

    public static readonly ActionGuardrailCustomWord None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onBlocked, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blocked => onBlocked(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlocked, Action onNone, Action<string> otherwise)
    {
        if (this == Blocked) onBlocked();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}

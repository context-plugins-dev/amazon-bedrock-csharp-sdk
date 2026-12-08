using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action for the managed word.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailManagedWord>))]
public sealed class ActionGuardrailManagedWord : OpenStringEnum<ActionGuardrailManagedWord>
{
    private ActionGuardrailManagedWord(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailManagedWord Blocked = new("BLOCKED");

    public static readonly ActionGuardrailManagedWord None = new("NONE");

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

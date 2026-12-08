using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The region filter action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailRegexFilter>))]
public sealed class ActionGuardrailRegexFilter : OpenStringEnum<ActionGuardrailRegexFilter>
{
    private ActionGuardrailRegexFilter(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailRegexFilter Anonymized = new("ANONYMIZED");

    public static readonly ActionGuardrailRegexFilter Blocked = new("BLOCKED");

    public static readonly ActionGuardrailRegexFilter None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAnonymized,
        Func<TResult> onBlocked,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Anonymized => onAnonymized(),
            _ when this == Blocked => onBlocked(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnonymized, Action onBlocked, Action onNone, Action<string> otherwise)
    {
        if (this == Anonymized) onAnonymized();
        else if (this == Blocked) onBlocked();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}

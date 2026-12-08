using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The PII entity filter action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailPiiEntityFilter>))]
public sealed class ActionGuardrailPiiEntityFilter : OpenStringEnum<ActionGuardrailPiiEntityFilter>
{
    private ActionGuardrailPiiEntityFilter(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailPiiEntityFilter Anonymized = new("ANONYMIZED");

    public static readonly ActionGuardrailPiiEntityFilter Blocked = new("BLOCKED");

    public static readonly ActionGuardrailPiiEntityFilter None = new("NONE");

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

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action taken in the response from the guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionApplyGuardrailResponse>))]
public sealed class ActionApplyGuardrailResponse : OpenStringEnum<ActionApplyGuardrailResponse>
{
    private ActionApplyGuardrailResponse(string value) : base(value)
    {
    }

    public static readonly ActionApplyGuardrailResponse None = new("NONE");

    public static readonly ActionApplyGuardrailResponse GuardrailIntervened = new("GUARDRAIL_INTERVENED");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onGuardrailIntervened,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == GuardrailIntervened => onGuardrailIntervened(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onGuardrailIntervened, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == GuardrailIntervened) onGuardrailIntervened();
        else otherwise(Value);
    }
}

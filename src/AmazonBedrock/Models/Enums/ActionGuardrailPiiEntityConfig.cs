using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Configure guardrail action when the PII entity is detected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGuardrailPiiEntityConfig>))]
public sealed class ActionGuardrailPiiEntityConfig : OpenStringEnum<ActionGuardrailPiiEntityConfig>
{
    private ActionGuardrailPiiEntityConfig(string value) : base(value)
    {
    }

    public static readonly ActionGuardrailPiiEntityConfig Block = new("BLOCK");

    public static readonly ActionGuardrailPiiEntityConfig Anonymize = new("ANONYMIZE");

    public static readonly ActionGuardrailPiiEntityConfig None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onBlock,
        Func<TResult> onAnonymize,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Block => onBlock(),
            _ when this == Anonymize => onAnonymize(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlock, Action onAnonymize, Action onNone, Action<string> otherwise)
    {
        if (this == Block) onBlock();
        else if (this == Anonymize) onAnonymize();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}

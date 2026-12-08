using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action to take when harmful content is detected in the output. Supported values include: BLOCK – Block the content and replace it with blocked messaging. NONE – Take no action but return detection information in the trace response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputActionGuardrailRegex>))]
public sealed class OutputActionGuardrailRegex : OpenStringEnum<OutputActionGuardrailRegex>
{
    private OutputActionGuardrailRegex(string value) : base(value)
    {
    }

    public static readonly OutputActionGuardrailRegex Block = new("BLOCK");

    public static readonly OutputActionGuardrailRegex Anonymize = new("ANONYMIZE");

    public static readonly OutputActionGuardrailRegex None = new("NONE");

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

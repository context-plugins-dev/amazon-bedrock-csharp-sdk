using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The configured guardrail action when PII entity is detected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionAmazonBedrockGuardrailsApi>))]
public sealed class ActionAmazonBedrockGuardrailsApi : OpenStringEnum<ActionAmazonBedrockGuardrailsApi>
{
    private ActionAmazonBedrockGuardrailsApi(string value) : base(value)
    {
    }

    public static readonly ActionAmazonBedrockGuardrailsApi Block = new("BLOCK");

    public static readonly ActionAmazonBedrockGuardrailsApi Anonymize = new("ANONYMIZE");

    public static readonly ActionAmazonBedrockGuardrailsApi None = new("NONE");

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

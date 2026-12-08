using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type details for the managed word filter in the Guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeBedrockAgentRuntimeGuardrailManagedWord>))]
public sealed class TypeBedrockAgentRuntimeGuardrailManagedWord : OpenStringEnum<TypeBedrockAgentRuntimeGuardrailManagedWord>
{
    private TypeBedrockAgentRuntimeGuardrailManagedWord(string value) : base(value)
    {
    }

    public static readonly TypeBedrockAgentRuntimeGuardrailManagedWord Profanity = new("PROFANITY");

    public TResult Match<TResult>(Func<TResult> onProfanity, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Profanity => onProfanity(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfanity, Action<string> otherwise)
    {
        if (this == Profanity) onProfanity();
        else otherwise(Value);
    }
}

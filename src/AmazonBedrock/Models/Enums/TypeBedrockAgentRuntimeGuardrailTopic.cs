using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type details on a specific topic in the Guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeBedrockAgentRuntimeGuardrailTopic>))]
public sealed class TypeBedrockAgentRuntimeGuardrailTopic : OpenStringEnum<TypeBedrockAgentRuntimeGuardrailTopic>
{
    private TypeBedrockAgentRuntimeGuardrailTopic(string value) : base(value)
    {
    }

    public static readonly TypeBedrockAgentRuntimeGuardrailTopic Deny = new("DENY");

    public TResult Match<TResult>(Func<TResult> onDeny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deny => onDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeny, Action<string> otherwise)
    {
        if (this == Deny) onDeny();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies to deny the topic.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockGuardrailsApi>))]
public sealed class TypeAmazonBedrockGuardrailsApi : OpenStringEnum<TypeAmazonBedrockGuardrailsApi>
{
    private TypeAmazonBedrockGuardrailsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockGuardrailsApi Deny = new("DENY");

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

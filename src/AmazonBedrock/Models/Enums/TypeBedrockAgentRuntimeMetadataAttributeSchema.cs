using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The attribute's type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeBedrockAgentRuntimeMetadataAttributeSchema>))]
public sealed class TypeBedrockAgentRuntimeMetadataAttributeSchema : OpenStringEnum<TypeBedrockAgentRuntimeMetadataAttributeSchema>
{
    private TypeBedrockAgentRuntimeMetadataAttributeSchema(string value) : base(value)
    {
    }

    public static readonly TypeBedrockAgentRuntimeMetadataAttributeSchema String = new("STRING");

    public static readonly TypeBedrockAgentRuntimeMetadataAttributeSchema Number = new("NUMBER");

    public static readonly TypeBedrockAgentRuntimeMetadataAttributeSchema Boolean = new("BOOLEAN");

    public static readonly TypeBedrockAgentRuntimeMetadataAttributeSchema StringList = new("STRING_LIST");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onBoolean,
        Func<TResult> onStringList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == Boolean => onBoolean(),
            _ when this == StringList => onStringList(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onNumber, Action onBoolean, Action onStringList, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == Boolean) onBoolean();
        else if (this == StringList) onStringList();
        else otherwise(Value);
    }
}

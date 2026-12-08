using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the metadata attribute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeMetadataAttributeValue>))]
public sealed class TypeMetadataAttributeValue : OpenStringEnum<TypeMetadataAttributeValue>
{
    private TypeMetadataAttributeValue(string value) : base(value)
    {
    }

    public static readonly TypeMetadataAttributeValue Boolean = new("BOOLEAN");

    public static readonly TypeMetadataAttributeValue Number = new("NUMBER");

    public static readonly TypeMetadataAttributeValue String = new("STRING");

    public static readonly TypeMetadataAttributeValue StringList = new("STRING_LIST");

    public TResult Match<TResult>(Func<TResult> onBoolean,
        Func<TResult> onNumber,
        Func<TResult> onString,
        Func<TResult> onStringList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Boolean => onBoolean(),
            _ when this == Number => onNumber(),
            _ when this == String => onString(),
            _ when this == StringList => onStringList(),
            _ => otherwise(Value)
        };

    public void Match(Action onBoolean, Action onNumber, Action onString, Action onStringList, Action<string> otherwise)
    {
        if (this == Boolean) onBoolean();
        else if (this == Number) onNumber();
        else if (this == String) onString();
        else if (this == StringList) onStringList();
        else otherwise(Value);
    }
}

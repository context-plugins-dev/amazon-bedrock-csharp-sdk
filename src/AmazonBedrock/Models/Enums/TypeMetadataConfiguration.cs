using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data type of the custom metadata field. Valid values are STRING and STRING_LIST.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeMetadataConfiguration>))]
public sealed class TypeMetadataConfiguration : OpenStringEnum<TypeMetadataConfiguration>
{
    private TypeMetadataConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeMetadataConfiguration String = new("STRING");

    public static readonly TypeMetadataConfiguration StringList = new("STRING_LIST");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onStringList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == StringList => onStringList(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onStringList, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == StringList) onStringList();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The MetadataValueType.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeMetadataSchemaEntry>))]
public sealed class TypeMetadataSchemaEntry : OpenStringEnum<TypeMetadataSchemaEntry>
{
    private TypeMetadataSchemaEntry(string value) : base(value)
    {
    }

    public static readonly TypeMetadataSchemaEntry String = new("STRING");

    public static readonly TypeMetadataSchemaEntry Stringlist = new("STRINGLIST");

    public static readonly TypeMetadataSchemaEntry Number = new("NUMBER");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onStringlist,
        Func<TResult> onNumber,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Stringlist => onStringlist(),
            _ when this == Number => onNumber(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onStringlist, Action onNumber, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Stringlist) onStringlist();
        else if (this == Number) onNumber();
        else otherwise(Value);
    }
}

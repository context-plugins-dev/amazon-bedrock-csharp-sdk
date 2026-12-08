using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data type of the indexed key.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeIndexedKey>))]
public sealed class TypeIndexedKey : OpenStringEnum<TypeIndexedKey>
{
    private TypeIndexedKey(string value) : base(value)
    {
    }

    public static readonly TypeIndexedKey String = new("STRING");

    public static readonly TypeIndexedKey Stringlist = new("STRINGLIST");

    public static readonly TypeIndexedKey Number = new("NUMBER");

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

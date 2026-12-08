using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data type of the parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeParameterDetail>))]
public sealed class TypeParameterDetail : OpenStringEnum<TypeParameterDetail>
{
    private TypeParameterDetail(string value) : base(value)
    {
    }

    public static readonly TypeParameterDetail String = new("string");

    public static readonly TypeParameterDetail Number = new("number");

    public static readonly TypeParameterDetail Integer = new("integer");

    public static readonly TypeParameterDetail Boolean = new("boolean");

    public static readonly TypeParameterDetail Array = new("array");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onInteger,
        Func<TResult> onBoolean,
        Func<TResult> onArray,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == Integer => onInteger(),
            _ when this == Boolean => onBoolean(),
            _ when this == Array => onArray(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onNumber,
        Action onInteger,
        Action onBoolean,
        Action onArray,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == Integer) onInteger();
        else if (this == Boolean) onBoolean();
        else if (this == Array) onArray();
        else otherwise(Value);
    }
}

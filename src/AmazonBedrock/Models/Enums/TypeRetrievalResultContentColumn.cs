using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data type of the value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRetrievalResultContentColumn>))]
public sealed class TypeRetrievalResultContentColumn : OpenStringEnum<TypeRetrievalResultContentColumn>
{
    private TypeRetrievalResultContentColumn(string value) : base(value)
    {
    }

    public static readonly TypeRetrievalResultContentColumn Blob = new("BLOB");

    public static readonly TypeRetrievalResultContentColumn Boolean = new("BOOLEAN");

    public static readonly TypeRetrievalResultContentColumn Double = new("DOUBLE");

    public static readonly TypeRetrievalResultContentColumn Null = new("NULL");

    public static readonly TypeRetrievalResultContentColumn Long = new("LONG");

    public static readonly TypeRetrievalResultContentColumn String = new("STRING");

    public TResult Match<TResult>(Func<TResult> onBlob,
        Func<TResult> onBoolean,
        Func<TResult> onDouble,
        Func<TResult> onNull,
        Func<TResult> onLong,
        Func<TResult> onString,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blob => onBlob(),
            _ when this == Boolean => onBoolean(),
            _ when this == Double => onDouble(),
            _ when this == Null => onNull(),
            _ when this == Long => onLong(),
            _ when this == String => onString(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlob,
        Action onBoolean,
        Action onDouble,
        Action onNull,
        Action onLong,
        Action onString,
        Action<string> otherwise)
    {
        if (this == Blob) onBlob();
        else if (this == Boolean) onBoolean();
        else if (this == Double) onDouble();
        else if (this == Null) onNull();
        else if (this == Long) onLong();
        else if (this == String) onString();
        else otherwise(Value);
    }
}

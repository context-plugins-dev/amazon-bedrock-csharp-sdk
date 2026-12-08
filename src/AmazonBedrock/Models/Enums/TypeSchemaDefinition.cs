using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the schema definition. This field specifies the data type of the schema.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSchemaDefinition>))]
public sealed class TypeSchemaDefinition : OpenStringEnum<TypeSchemaDefinition>
{
    private TypeSchemaDefinition(string value) : base(value)
    {
    }

    public static readonly TypeSchemaDefinition String = new("string");

    public static readonly TypeSchemaDefinition Number = new("number");

    public static readonly TypeSchemaDefinition Object = new("object");

    public static readonly TypeSchemaDefinition Array = new("array");

    public static readonly TypeSchemaDefinition Boolean = new("boolean");

    public static readonly TypeSchemaDefinition Integer = new("integer");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onObject,
        Func<TResult> onArray,
        Func<TResult> onBoolean,
        Func<TResult> onInteger,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == Object => onObject(),
            _ when this == Array => onArray(),
            _ when this == Boolean => onBoolean(),
            _ when this == Integer => onInteger(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onNumber,
        Action onObject,
        Action onArray,
        Action onBoolean,
        Action onInteger,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == Object) onObject();
        else if (this == Array) onArray();
        else if (this == Boolean) onBoolean();
        else if (this == Integer) onInteger();
        else otherwise(Value);
    }
}

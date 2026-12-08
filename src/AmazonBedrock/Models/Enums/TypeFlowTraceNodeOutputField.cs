using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data type of the output field for compatibility validation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFlowTraceNodeOutputField>))]
public sealed class TypeFlowTraceNodeOutputField : OpenStringEnum<TypeFlowTraceNodeOutputField>
{
    private TypeFlowTraceNodeOutputField(string value) : base(value)
    {
    }

    public static readonly TypeFlowTraceNodeOutputField String = new("String");

    public static readonly TypeFlowTraceNodeOutputField Number = new("Number");

    public static readonly TypeFlowTraceNodeOutputField Boolean = new("Boolean");

    public static readonly TypeFlowTraceNodeOutputField Object = new("Object");

    public static readonly TypeFlowTraceNodeOutputField Array = new("Array");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onBoolean,
        Func<TResult> onObject,
        Func<TResult> onArray,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == Boolean => onBoolean(),
            _ when this == Object => onObject(),
            _ when this == Array => onArray(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onNumber,
        Action onBoolean,
        Action onObject,
        Action onArray,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == Boolean) onBoolean();
        else if (this == Object) onObject();
        else if (this == Array) onArray();
        else otherwise(Value);
    }
}

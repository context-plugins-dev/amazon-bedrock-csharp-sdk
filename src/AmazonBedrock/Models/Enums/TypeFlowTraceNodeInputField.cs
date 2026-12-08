using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data type of the input field for compatibility validation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFlowTraceNodeInputField>))]
public sealed class TypeFlowTraceNodeInputField : OpenStringEnum<TypeFlowTraceNodeInputField>
{
    private TypeFlowTraceNodeInputField(string value) : base(value)
    {
    }

    public static readonly TypeFlowTraceNodeInputField String = new("String");

    public static readonly TypeFlowTraceNodeInputField Number = new("Number");

    public static readonly TypeFlowTraceNodeInputField Boolean = new("Boolean");

    public static readonly TypeFlowTraceNodeInputField Object = new("Object");

    public static readonly TypeFlowTraceNodeInputField Array = new("Array");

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

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The expected data type for the node output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails>))]
public sealed class ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails : OpenStringEnum<ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails>
{
    private ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails(string value) : base(value)
    {
    }

    public static readonly ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails String = new("String");

    public static readonly ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails Number = new("Number");

    public static readonly ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails Boolean = new("Boolean");

    public static readonly ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails Object = new("Object");

    public static readonly ExpectedTypeMismatchedNodeOutputTypeFlowValidationDetails Array = new("Array");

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

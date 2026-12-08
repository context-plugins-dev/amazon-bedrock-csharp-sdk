using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// How fulfillment of the action is handled. For more information, see Handling fulfillment of the action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionType>))]
public sealed class ExecutionType : OpenStringEnum<ExecutionType>
{
    private ExecutionType(string value) : base(value)
    {
    }

    public static readonly ExecutionType Lambda = new("LAMBDA");

    public static readonly ExecutionType ReturnControl = new("RETURN_CONTROL");

    public TResult Match<TResult>(Func<TResult> onLambda,
        Func<TResult> onReturnControl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lambda => onLambda(),
            _ when this == ReturnControl => onReturnControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onLambda, Action onReturnControl, Action<string> otherwise)
    {
        if (this == Lambda) onLambda();
        else if (this == ReturnControl) onReturnControl();
        else otherwise(Value);
    }
}

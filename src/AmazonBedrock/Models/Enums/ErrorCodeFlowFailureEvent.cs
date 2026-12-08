using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The error code that identifies the type of failure that occurred.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeFlowFailureEvent>))]
public sealed class ErrorCodeFlowFailureEvent : OpenStringEnum<ErrorCodeFlowFailureEvent>
{
    private ErrorCodeFlowFailureEvent(string value) : base(value)
    {
    }

    public static readonly ErrorCodeFlowFailureEvent Validation = new("VALIDATION");

    public static readonly ErrorCodeFlowFailureEvent InternalServer = new("INTERNAL_SERVER");

    public static readonly ErrorCodeFlowFailureEvent NodeExecutionFailed = new("NODE_EXECUTION_FAILED");

    public TResult Match<TResult>(Func<TResult> onValidation,
        Func<TResult> onInternalServer,
        Func<TResult> onNodeExecutionFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Validation => onValidation(),
            _ when this == InternalServer => onInternalServer(),
            _ when this == NodeExecutionFailed => onNodeExecutionFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidation,
        Action onInternalServer,
        Action onNodeExecutionFailed,
        Action<string> otherwise)
    {
        if (this == Validation) onValidation();
        else if (this == InternalServer) onInternalServer();
        else if (this == NodeExecutionFailed) onNodeExecutionFailed();
        else otherwise(Value);
    }
}

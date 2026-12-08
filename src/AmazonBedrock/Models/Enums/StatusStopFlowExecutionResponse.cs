using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The updated status of the flow execution after the stop request. This will typically be ABORTED if the execution was successfully stopped.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStopFlowExecutionResponse>))]
public sealed class StatusStopFlowExecutionResponse : OpenStringEnum<StatusStopFlowExecutionResponse>
{
    private StatusStopFlowExecutionResponse(string value) : base(value)
    {
    }

    public static readonly StatusStopFlowExecutionResponse Running = new("Running");

    public static readonly StatusStopFlowExecutionResponse Succeeded = new("Succeeded");

    public static readonly StatusStopFlowExecutionResponse Failed = new("Failed");

    public static readonly StatusStopFlowExecutionResponse TimedOut = new("TimedOut");

    public static readonly StatusStopFlowExecutionResponse Aborted = new("Aborted");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onTimedOut,
        Func<TResult> onAborted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == Aborted => onAborted(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning,
        Action onSucceeded,
        Action onFailed,
        Action onTimedOut,
        Action onAborted,
        Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == TimedOut) onTimedOut();
        else if (this == Aborted) onAborted();
        else otherwise(Value);
    }
}

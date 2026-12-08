using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the current step.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAgenticRetrieveTraceEventAttributes>))]
public sealed class StatusAgenticRetrieveTraceEventAttributes : OpenStringEnum<StatusAgenticRetrieveTraceEventAttributes>
{
    private StatusAgenticRetrieveTraceEventAttributes(string value) : base(value)
    {
    }

    public static readonly StatusAgenticRetrieveTraceEventAttributes InProgress = new("IN_PROGRESS");

    public static readonly StatusAgenticRetrieveTraceEventAttributes Succeeded = new("SUCCEEDED");

    public static readonly StatusAgenticRetrieveTraceEventAttributes Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

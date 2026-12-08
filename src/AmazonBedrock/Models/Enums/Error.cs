using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The error code for the type of error that occurred.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Error>))]
public sealed class Error : OpenStringEnum<Error>
{
    private Error(string value) : base(value)
    {
    }

    public static readonly Error ExecutionTimedOut = new("ExecutionTimedOut");

    public TResult Match<TResult>(Func<TResult> onExecutionTimedOut, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ExecutionTimedOut => onExecutionTimedOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onExecutionTimedOut, Action<string> otherwise)
    {
        if (this == ExecutionTimedOut) onExecutionTimedOut();
        else otherwise(Value);
    }
}

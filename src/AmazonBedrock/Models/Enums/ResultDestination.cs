using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The destination where evaluation results are written. Valid values: DEDICATED_LOG_GROUP (default) – Writes results to a dedicated result log group. SOURCE_LOG_GROUP – Writes results back to the log group that the agent traces were read from. If you use this value, don't specify logGroupName.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResultDestination>))]
public sealed class ResultDestination : OpenStringEnum<ResultDestination>
{
    private ResultDestination(string value) : base(value)
    {
    }

    public static readonly ResultDestination DedicatedLogGroup = new("DEDICATED_LOG_GROUP");

    public static readonly ResultDestination SourceLogGroup = new("SOURCE_LOG_GROUP");

    public TResult Match<TResult>(Func<TResult> onDedicatedLogGroup,
        Func<TResult> onSourceLogGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DedicatedLogGroup => onDedicatedLogGroup(),
            _ when this == SourceLogGroup => onSourceLogGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onDedicatedLogGroup, Action onSourceLogGroup, Action<string> otherwise)
    {
        if (this == DedicatedLogGroup) onDedicatedLogGroup();
        else if (this == SourceLogGroup) onSourceLogGroup();
        else otherwise(Value);
    }
}

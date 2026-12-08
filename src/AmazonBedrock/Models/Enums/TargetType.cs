using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of location that targetId refers to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetType>))]
public sealed class TargetType : OpenStringEnum<TargetType>
{
    private TargetType(string value) : base(value)
    {
    }

    public static readonly TargetType SpanId = new("SPAN_ID");

    public static readonly TargetType TraceId = new("TRACE_ID");

    public static readonly TargetType SpanName = new("SPAN_NAME");

    public TResult Match<TResult>(Func<TResult> onSpanId,
        Func<TResult> onTraceId,
        Func<TResult> onSpanName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SpanId => onSpanId(),
            _ when this == TraceId => onTraceId(),
            _ when this == SpanName => onSpanName(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpanId, Action onTraceId, Action onSpanName, Action<string> otherwise)
    {
        if (this == SpanId) onSpanId();
        else if (this == TraceId) onTraceId();
        else if (this == SpanName) onSpanName();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the code interpreter sessions to list. Valid values include ACTIVE, STOPPING, and STOPPED. If not specified, sessions with any status are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCodeInterpretersSessionsListRequest>))]
public sealed class StatusCodeInterpretersSessionsListRequest : OpenStringEnum<StatusCodeInterpretersSessionsListRequest>
{
    private StatusCodeInterpretersSessionsListRequest(string value) : base(value)
    {
    }

    public static readonly StatusCodeInterpretersSessionsListRequest Ready = new("READY");

    public static readonly StatusCodeInterpretersSessionsListRequest Terminated = new("TERMINATED");

    public TResult Match<TResult>(Func<TResult> onReady, Func<TResult> onTerminated, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Terminated => onTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onTerminated, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Terminated) onTerminated();
        else otherwise(Value);
    }
}

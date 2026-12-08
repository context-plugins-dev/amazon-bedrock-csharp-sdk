using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the code interpreter session. Possible values include ACTIVE, STOPPING, and STOPPED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTerminated>))]
public sealed class StatusTerminated : OpenStringEnum<StatusTerminated>
{
    private StatusTerminated(string value) : base(value)
    {
    }

    public static readonly StatusTerminated Ready = new("READY");

    public static readonly StatusTerminated Terminated = new("TERMINATED");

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

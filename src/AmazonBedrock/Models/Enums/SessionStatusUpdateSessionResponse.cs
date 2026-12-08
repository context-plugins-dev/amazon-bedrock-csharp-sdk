using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the session you updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SessionStatusUpdateSessionResponse>))]
public sealed class SessionStatusUpdateSessionResponse : OpenStringEnum<SessionStatusUpdateSessionResponse>
{
    private SessionStatusUpdateSessionResponse(string value) : base(value)
    {
    }

    public static readonly SessionStatusUpdateSessionResponse Active = new("ACTIVE");

    public static readonly SessionStatusUpdateSessionResponse Expired = new("EXPIRED");

    public static readonly SessionStatusUpdateSessionResponse Ended = new("ENDED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<TResult> onEnded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ when this == Ended => onEnded(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onExpired, Action onEnded, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else if (this == Ended) onEnded();
        else otherwise(Value);
    }
}

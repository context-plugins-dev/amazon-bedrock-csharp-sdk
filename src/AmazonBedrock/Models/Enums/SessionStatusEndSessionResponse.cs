using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the session you ended.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SessionStatusEndSessionResponse>))]
public sealed class SessionStatusEndSessionResponse : OpenStringEnum<SessionStatusEndSessionResponse>
{
    private SessionStatusEndSessionResponse(string value) : base(value)
    {
    }

    public static readonly SessionStatusEndSessionResponse Active = new("ACTIVE");

    public static readonly SessionStatusEndSessionResponse Expired = new("EXPIRED");

    public static readonly SessionStatusEndSessionResponse Ended = new("ENDED");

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

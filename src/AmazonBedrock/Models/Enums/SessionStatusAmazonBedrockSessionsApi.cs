using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the session.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SessionStatusAmazonBedrockSessionsApi>))]
public sealed class SessionStatusAmazonBedrockSessionsApi : OpenStringEnum<SessionStatusAmazonBedrockSessionsApi>
{
    private SessionStatusAmazonBedrockSessionsApi(string value) : base(value)
    {
    }

    public static readonly SessionStatusAmazonBedrockSessionsApi Active = new("ACTIVE");

    public static readonly SessionStatusAmazonBedrockSessionsApi Expired = new("EXPIRED");

    public static readonly SessionStatusAmazonBedrockSessionsApi Ended = new("ENDED");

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

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Status indicating whether the user's authorization session is in progress or has failed. This helps determine the next steps in the OAuth2 authentication flow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SessionStatus>))]
public sealed class SessionStatus : OpenStringEnum<SessionStatus>
{
    private SessionStatus(string value) : base(value)
    {
    }

    public static readonly SessionStatus InProgress = new("IN_PROGRESS");

    public static readonly SessionStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

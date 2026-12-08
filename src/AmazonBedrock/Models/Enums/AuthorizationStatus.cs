using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Authorization status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizationStatus>))]
public sealed class AuthorizationStatus : OpenStringEnum<AuthorizationStatus>
{
    private AuthorizationStatus(string value) : base(value)
    {
    }

    public static readonly AuthorizationStatus Authorized = new("AUTHORIZED");

    public static readonly AuthorizationStatus NotAuthorized = new("NOT_AUTHORIZED");

    public TResult Match<TResult>(Func<TResult> onAuthorized,
        Func<TResult> onNotAuthorized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Authorized => onAuthorized(),
            _ when this == NotAuthorized => onNotAuthorized(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthorized, Action onNotAuthorized, Action<string> otherwise)
    {
        if (this == Authorized) onAuthorized();
        else if (this == NotAuthorized) onNotAuthorized();
        else otherwise(Value);
    }
}

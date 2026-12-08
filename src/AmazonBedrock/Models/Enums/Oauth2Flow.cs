using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of flow to be performed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Oauth2Flow>))]
public sealed class Oauth2Flow : OpenStringEnum<Oauth2Flow>
{
    private Oauth2Flow(string value) : base(value)
    {
    }

    public static readonly Oauth2Flow UserFederation = new("USER_FEDERATION");

    public static readonly Oauth2Flow M2M = new("M2M");

    public static readonly Oauth2Flow OnBehalfOfTokenExchange = new("ON_BEHALF_OF_TOKEN_EXCHANGE");

    public TResult Match<TResult>(Func<TResult> onUserFederation,
        Func<TResult> onM2M,
        Func<TResult> onOnBehalfOfTokenExchange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UserFederation => onUserFederation(),
            _ when this == M2M => onM2M(),
            _ when this == OnBehalfOfTokenExchange => onOnBehalfOfTokenExchange(),
            _ => otherwise(Value)
        };

    public void Match(Action onUserFederation, Action onM2M, Action onOnBehalfOfTokenExchange, Action<string> otherwise)
    {
        if (this == UserFederation) onUserFederation();
        else if (this == M2M) onM2M();
        else if (this == OnBehalfOfTokenExchange) onOnBehalfOfTokenExchange();
        else otherwise(Value);
    }
}

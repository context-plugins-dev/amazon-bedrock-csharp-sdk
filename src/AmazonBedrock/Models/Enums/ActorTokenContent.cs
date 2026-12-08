using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The content type for the actor token in the token exchange.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActorTokenContent>))]
public sealed class ActorTokenContent : OpenStringEnum<ActorTokenContent>
{
    private ActorTokenContent(string value) : base(value)
    {
    }

    public static readonly ActorTokenContent None = new("NONE");

    public static readonly ActorTokenContent M2M = new("M2M");

    public static readonly ActorTokenContent AwsIamIdTokenJwt = new("AWS_IAM_ID_TOKEN_JWT");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onM2M,
        Func<TResult> onAwsIamIdTokenJwt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == M2M => onM2M(),
            _ when this == AwsIamIdTokenJwt => onAwsIamIdTokenJwt(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onM2M, Action onAwsIamIdTokenJwt, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == M2M) onM2M();
        else if (this == AwsIamIdTokenJwt) onAwsIamIdTokenJwt();
        else otherwise(Value);
    }
}

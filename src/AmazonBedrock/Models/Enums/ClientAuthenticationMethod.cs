using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The client authentication method used when authenticating with the token endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClientAuthenticationMethod>))]
public sealed class ClientAuthenticationMethod : OpenStringEnum<ClientAuthenticationMethod>
{
    private ClientAuthenticationMethod(string value) : base(value)
    {
    }

    public static readonly ClientAuthenticationMethod ClientSecretBasic = new("CLIENT_SECRET_BASIC");

    public static readonly ClientAuthenticationMethod ClientSecretPost = new("CLIENT_SECRET_POST");

    public static readonly ClientAuthenticationMethod AwsIamIdTokenJwt = new("AWS_IAM_ID_TOKEN_JWT");

    public static readonly ClientAuthenticationMethod PrivateKeyJwt = new("PRIVATE_KEY_JWT");

    public TResult Match<TResult>(Func<TResult> onClientSecretBasic,
        Func<TResult> onClientSecretPost,
        Func<TResult> onAwsIamIdTokenJwt,
        Func<TResult> onPrivateKeyJwt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClientSecretBasic => onClientSecretBasic(),
            _ when this == ClientSecretPost => onClientSecretPost(),
            _ when this == AwsIamIdTokenJwt => onAwsIamIdTokenJwt(),
            _ when this == PrivateKeyJwt => onPrivateKeyJwt(),
            _ => otherwise(Value)
        };

    public void Match(Action onClientSecretBasic,
        Action onClientSecretPost,
        Action onAwsIamIdTokenJwt,
        Action onPrivateKeyJwt,
        Action<string> otherwise)
    {
        if (this == ClientSecretBasic) onClientSecretBasic();
        else if (this == ClientSecretPost) onClientSecretPost();
        else if (this == AwsIamIdTokenJwt) onAwsIamIdTokenJwt();
        else if (this == PrivateKeyJwt) onPrivateKeyJwt();
        else otherwise(Value);
    }
}

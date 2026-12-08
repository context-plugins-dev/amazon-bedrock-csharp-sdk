using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The network mode for the AgentCore Runtime.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkModeAmazonBedrockHarnessesApi>))]
public sealed class NetworkModeAmazonBedrockHarnessesApi : OpenStringEnum<NetworkModeAmazonBedrockHarnessesApi>
{
    private NetworkModeAmazonBedrockHarnessesApi(string value) : base(value)
    {
    }

    public static readonly NetworkModeAmazonBedrockHarnessesApi Public = new("PUBLIC");

    public static readonly NetworkModeAmazonBedrockHarnessesApi Vpc = new("VPC");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onVpc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Vpc => onVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onVpc, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Vpc) onVpc();
        else otherwise(Value);
    }
}

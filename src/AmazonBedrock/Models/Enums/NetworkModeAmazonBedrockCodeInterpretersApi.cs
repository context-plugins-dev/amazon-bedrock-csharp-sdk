using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The network mode for the code interpreter. This field specifies how the code interpreter connects to the network.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkModeAmazonBedrockCodeInterpretersApi>))]
public sealed class NetworkModeAmazonBedrockCodeInterpretersApi : OpenStringEnum<NetworkModeAmazonBedrockCodeInterpretersApi>
{
    private NetworkModeAmazonBedrockCodeInterpretersApi(string value) : base(value)
    {
    }

    public static readonly NetworkModeAmazonBedrockCodeInterpretersApi Public = new("PUBLIC");

    public static readonly NetworkModeAmazonBedrockCodeInterpretersApi Sandbox = new("SANDBOX");

    public static readonly NetworkModeAmazonBedrockCodeInterpretersApi Vpc = new("VPC");

    public TResult Match<TResult>(Func<TResult> onPublic,
        Func<TResult> onSandbox,
        Func<TResult> onVpc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Sandbox => onSandbox(),
            _ when this == Vpc => onVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onSandbox, Action onVpc, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Sandbox) onSandbox();
        else if (this == Vpc) onVpc();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The network mode for the browser. This field specifies how the browser connects to the network.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkMode>))]
public sealed class NetworkMode : OpenStringEnum<NetworkMode>
{
    private NetworkMode(string value) : base(value)
    {
    }

    public static readonly NetworkMode Public = new("PUBLIC");

    public static readonly NetworkMode Vpc = new("VPC");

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

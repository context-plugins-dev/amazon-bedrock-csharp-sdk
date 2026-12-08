using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The IP address type for the resource configuration endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndpointIpAddressType>))]
public sealed class EndpointIpAddressType : OpenStringEnum<EndpointIpAddressType>
{
    private EndpointIpAddressType(string value) : base(value)
    {
    }

    public static readonly EndpointIpAddressType Ipv4 = new("IPV4");

    public static readonly EndpointIpAddressType Ipv6 = new("IPV6");

    public TResult Match<TResult>(Func<TResult> onIpv4, Func<TResult> onIpv6, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Ipv6 => onIpv6(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onIpv6, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Ipv6) onIpv6();
        else otherwise(Value);
    }
}

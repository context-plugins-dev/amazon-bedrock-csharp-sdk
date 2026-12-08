using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The protocol used to connect to the resource. Specify HTTP for plaintext or HTTPS for TLS. When you specify HTTPS, you must also provide tlsServerName.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolKnowledgebasesVpcconfigurationsRequest>))]
public sealed class ProtocolKnowledgebasesVpcconfigurationsRequest : OpenStringEnum<ProtocolKnowledgebasesVpcconfigurationsRequest>
{
    private ProtocolKnowledgebasesVpcconfigurationsRequest(string value) : base(value)
    {
    }

    public static readonly ProtocolKnowledgebasesVpcconfigurationsRequest Http = new("HTTP");

    public static readonly ProtocolKnowledgebasesVpcconfigurationsRequest Https = new("HTTPS");

    public TResult Match<TResult>(Func<TResult> onHttp, Func<TResult> onHttps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ when this == Https => onHttps(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action onHttps, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else if (this == Https) onHttps();
        else otherwise(Value);
    }
}

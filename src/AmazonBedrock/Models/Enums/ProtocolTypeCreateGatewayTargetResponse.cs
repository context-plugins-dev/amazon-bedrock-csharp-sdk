using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The protocol type of the created gateway target.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolTypeCreateGatewayTargetResponse>))]
public sealed class ProtocolTypeCreateGatewayTargetResponse : OpenStringEnum<ProtocolTypeCreateGatewayTargetResponse>
{
    private ProtocolTypeCreateGatewayTargetResponse(string value) : base(value)
    {
    }

    public static readonly ProtocolTypeCreateGatewayTargetResponse Mcp = new("MCP");

    public static readonly ProtocolTypeCreateGatewayTargetResponse Http = new("HTTP");

    public TResult Match<TResult>(Func<TResult> onMcp, Func<TResult> onHttp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mcp => onMcp(),
            _ when this == Http => onHttp(),
            _ => otherwise(Value)
        };

    public void Match(Action onMcp, Action onHttp, Action<string> otherwise)
    {
        if (this == Mcp) onMcp();
        else if (this == Http) onHttp();
        else otherwise(Value);
    }
}

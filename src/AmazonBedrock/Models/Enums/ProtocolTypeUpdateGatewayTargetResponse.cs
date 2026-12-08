using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The protocol type of the updated gateway target.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolTypeUpdateGatewayTargetResponse>))]
public sealed class ProtocolTypeUpdateGatewayTargetResponse : OpenStringEnum<ProtocolTypeUpdateGatewayTargetResponse>
{
    private ProtocolTypeUpdateGatewayTargetResponse(string value) : base(value)
    {
    }

    public static readonly ProtocolTypeUpdateGatewayTargetResponse Mcp = new("MCP");

    public static readonly ProtocolTypeUpdateGatewayTargetResponse Http = new("HTTP");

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

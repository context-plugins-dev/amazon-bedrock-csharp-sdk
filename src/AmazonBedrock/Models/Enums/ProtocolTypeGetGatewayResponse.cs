using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Protocol applied to a gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolTypeGetGatewayResponse>))]
public sealed class ProtocolTypeGetGatewayResponse : OpenStringEnum<ProtocolTypeGetGatewayResponse>
{
    private ProtocolTypeGetGatewayResponse(string value) : base(value)
    {
    }

    public static readonly ProtocolTypeGetGatewayResponse Mcp = new("MCP");

    public TResult Match<TResult>(Func<TResult> onMcp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mcp => onMcp(),
            _ => otherwise(Value)
        };

    public void Match(Action onMcp, Action<string> otherwise)
    {
        if (this == Mcp) onMcp();
        else otherwise(Value);
    }
}

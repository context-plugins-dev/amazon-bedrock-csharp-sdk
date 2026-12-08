using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The protocol type of the gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolType>))]
public sealed class ProtocolType : OpenStringEnum<ProtocolType>
{
    private ProtocolType(string value) : base(value)
    {
    }

    public static readonly ProtocolType Mcp = new("MCP");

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

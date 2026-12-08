using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The server protocol for the agent runtime. This field specifies which protocol the agent runtime uses to communicate with clients.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServerProtocol>))]
public sealed class ServerProtocol : OpenStringEnum<ServerProtocol>
{
    private ServerProtocol(string value) : base(value)
    {
    }

    public static readonly ServerProtocol Mcp = new("MCP");

    public static readonly ServerProtocol Http = new("HTTP");

    public static readonly ServerProtocol A2A = new("A2A");

    public static readonly ServerProtocol Agui = new("AGUI");

    public TResult Match<TResult>(Func<TResult> onMcp,
        Func<TResult> onHttp,
        Func<TResult> onA2A,
        Func<TResult> onAgui,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mcp => onMcp(),
            _ when this == Http => onHttp(),
            _ when this == A2A => onA2A(),
            _ when this == Agui => onAgui(),
            _ => otherwise(Value)
        };

    public void Match(Action onMcp, Action onHttp, Action onA2A, Action onAgui, Action<string> otherwise)
    {
        if (this == Mcp) onMcp();
        else if (this == Http) onHttp();
        else if (this == A2A) onA2A();
        else if (this == Agui) onAgui();
        else otherwise(Value);
    }
}

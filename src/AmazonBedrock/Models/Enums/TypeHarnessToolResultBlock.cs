using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of tool use that produced this result.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeHarnessToolResultBlock>))]
public sealed class TypeHarnessToolResultBlock : OpenStringEnum<TypeHarnessToolResultBlock>
{
    private TypeHarnessToolResultBlock(string value) : base(value)
    {
    }

    public static readonly TypeHarnessToolResultBlock ToolUse = new("tool_use");

    public static readonly TypeHarnessToolResultBlock ServerToolUse = new("server_tool_use");

    public static readonly TypeHarnessToolResultBlock McpToolUse = new("mcp_tool_use");

    public TResult Match<TResult>(Func<TResult> onToolUse,
        Func<TResult> onServerToolUse,
        Func<TResult> onMcpToolUse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ToolUse => onToolUse(),
            _ when this == ServerToolUse => onServerToolUse(),
            _ when this == McpToolUse => onMcpToolUse(),
            _ => otherwise(Value)
        };

    public void Match(Action onToolUse, Action onServerToolUse, Action onMcpToolUse, Action<string> otherwise)
    {
        if (this == ToolUse) onToolUse();
        else if (this == ServerToolUse) onServerToolUse();
        else if (this == McpToolUse) onMcpToolUse();
        else otherwise(Value);
    }
}

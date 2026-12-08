using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type for the tool request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeToolUseBlock>))]
public sealed class TypeToolUseBlock : OpenStringEnum<TypeToolUseBlock>
{
    private TypeToolUseBlock(string value) : base(value)
    {
    }

    public static readonly TypeToolUseBlock ServerToolUse = new("server_tool_use");

    public TResult Match<TResult>(Func<TResult> onServerToolUse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServerToolUse => onServerToolUse(),
            _ => otherwise(Value)
        };

    public void Match(Action onServerToolUse, Action<string> otherwise)
    {
        if (this == ServerToolUse) onServerToolUse();
        else otherwise(Value);
    }
}

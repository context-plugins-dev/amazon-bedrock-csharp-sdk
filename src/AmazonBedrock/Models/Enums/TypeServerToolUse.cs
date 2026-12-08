using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type for the tool request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeServerToolUse>))]
public sealed class TypeServerToolUse : OpenStringEnum<TypeServerToolUse>
{
    private TypeServerToolUse(string value) : base(value)
    {
    }

    public static readonly TypeServerToolUse ServerToolUse = new("server_tool_use");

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

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies how the source files will be used by the code interpreter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UseCase>))]
public sealed class UseCase : OpenStringEnum<UseCase>
{
    private UseCase(string value) : base(value)
    {
    }

    public static readonly UseCase CodeInterpreter = new("CODE_INTERPRETER");

    public static readonly UseCase Chat = new("CHAT");

    public TResult Match<TResult>(Func<TResult> onCodeInterpreter,
        Func<TResult> onChat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeInterpreter => onCodeInterpreter(),
            _ when this == Chat => onChat(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeInterpreter, Action onChat, Action<string> otherwise)
    {
        if (this == CodeInterpreter) onCodeInterpreter();
        else if (this == Chat) onChat();
        else otherwise(Value);
    }
}

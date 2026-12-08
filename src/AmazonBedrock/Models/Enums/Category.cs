using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The category of the input field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Category>))]
public sealed class Category : OpenStringEnum<Category>
{
    private Category(string value) : base(value)
    {
    }

    public static readonly Category LoopCondition = new("LoopCondition");

    public static readonly Category ReturnValueToLoopStart = new("ReturnValueToLoopStart");

    public static readonly Category ExitLoop = new("ExitLoop");

    public TResult Match<TResult>(Func<TResult> onLoopCondition,
        Func<TResult> onReturnValueToLoopStart,
        Func<TResult> onExitLoop,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LoopCondition => onLoopCondition(),
            _ when this == ReturnValueToLoopStart => onReturnValueToLoopStart(),
            _ when this == ExitLoop => onExitLoop(),
            _ => otherwise(Value)
        };

    public void Match(Action onLoopCondition,
        Action onReturnValueToLoopStart,
        Action onExitLoop,
        Action<string> otherwise)
    {
        if (this == LoopCondition) onLoopCondition();
        else if (this == ReturnValueToLoopStart) onReturnValueToLoopStart();
        else if (this == ExitLoop) onExitLoop();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The programming language of the code to execute. This tells the code interpreter which language runtime to use for execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LanguageToolArguments>))]
public sealed class LanguageToolArguments : OpenStringEnum<LanguageToolArguments>
{
    private LanguageToolArguments(string value) : base(value)
    {
    }

    public static readonly LanguageToolArguments Python = new("python");

    public static readonly LanguageToolArguments Javascript = new("javascript");

    public static readonly LanguageToolArguments Typescript = new("typescript");

    public TResult Match<TResult>(Func<TResult> onPython,
        Func<TResult> onJavascript,
        Func<TResult> onTypescript,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Python => onPython(),
            _ when this == Javascript => onJavascript(),
            _ when this == Typescript => onTypescript(),
            _ => otherwise(Value)
        };

    public void Match(Action onPython, Action onJavascript, Action onTypescript, Action<string> otherwise)
    {
        if (this == Python) onPython();
        else if (this == Javascript) onJavascript();
        else if (this == Typescript) onTypescript();
        else otherwise(Value);
    }
}

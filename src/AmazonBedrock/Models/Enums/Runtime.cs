using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The runtime environment to use for code execution. If not specified, defaults to deno for JavaScript and TypeScript.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Runtime>))]
public sealed class Runtime : OpenStringEnum<Runtime>
{
    private Runtime(string value) : base(value)
    {
    }

    public static readonly Runtime Nodejs = new("nodejs");

    public static readonly Runtime Deno = new("deno");

    public static readonly Runtime Python = new("python");

    public TResult Match<TResult>(Func<TResult> onNodejs,
        Func<TResult> onDeno,
        Func<TResult> onPython,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Nodejs => onNodejs(),
            _ when this == Deno => onDeno(),
            _ when this == Python => onPython(),
            _ => otherwise(Value)
        };

    public void Match(Action onNodejs, Action onDeno, Action onPython, Action<string> otherwise)
    {
        if (this == Nodejs) onNodejs();
        else if (this == Deno) onDeno();
        else if (this == Python) onPython();
        else otherwise(Value);
    }
}

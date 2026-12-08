using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether to override the default parser Lambda function when parsing the raw foundation model output in the part of the agent sequence defined by the promptType.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParserModeModelInvocationInput>))]
public sealed class ParserModeModelInvocationInput : OpenStringEnum<ParserModeModelInvocationInput>
{
    private ParserModeModelInvocationInput(string value) : base(value)
    {
    }

    public static readonly ParserModeModelInvocationInput Default = new("DEFAULT");

    public static readonly ParserModeModelInvocationInput Overridden = new("OVERRIDDEN");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onOverridden,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Overridden => onOverridden(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onOverridden, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Overridden) onOverridden();
        else otherwise(Value);
    }
}

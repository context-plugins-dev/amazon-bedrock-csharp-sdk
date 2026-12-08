using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether the default prompt template was OVERRIDDEN. If it was, the basePromptTemplate that was set in the PromptOverrideConfiguration object when the agent was created or updated is used instead.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PromptCreationModeModelInvocationInput>))]
public sealed class PromptCreationModeModelInvocationInput : OpenStringEnum<PromptCreationModeModelInvocationInput>
{
    private PromptCreationModeModelInvocationInput(string value) : base(value)
    {
    }

    public static readonly PromptCreationModeModelInvocationInput Default = new("DEFAULT");

    public static readonly PromptCreationModeModelInvocationInput Overridden = new("OVERRIDDEN");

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

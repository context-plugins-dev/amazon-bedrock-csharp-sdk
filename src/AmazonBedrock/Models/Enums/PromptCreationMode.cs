using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether to override the default prompt template for this promptType. Set this value to OVERRIDDEN to use the prompt that you provide in the basePromptTemplate. If you leave it as DEFAULT, the agent uses a default prompt template.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PromptCreationMode>))]
public sealed class PromptCreationMode : OpenStringEnum<PromptCreationMode>
{
    private PromptCreationMode(string value) : base(value)
    {
    }

    public static readonly PromptCreationMode Default = new("DEFAULT");

    public static readonly PromptCreationMode Overridden = new("OVERRIDDEN");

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

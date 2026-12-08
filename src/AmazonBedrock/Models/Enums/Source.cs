using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies what output is prompting the agent to reprompt the input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source ActionGroup = new("ACTION_GROUP");

    public static readonly Source KnowledgeBase = new("KNOWLEDGE_BASE");

    public static readonly Source Parser = new("PARSER");

    public TResult Match<TResult>(Func<TResult> onActionGroup,
        Func<TResult> onKnowledgeBase,
        Func<TResult> onParser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ActionGroup => onActionGroup(),
            _ when this == KnowledgeBase => onKnowledgeBase(),
            _ when this == Parser => onParser(),
            _ => otherwise(Value)
        };

    public void Match(Action onActionGroup, Action onKnowledgeBase, Action onParser, Action<string> otherwise)
    {
        if (this == ActionGroup) onActionGroup();
        else if (this == KnowledgeBase) onKnowledgeBase();
        else if (this == Parser) onParser();
        else otherwise(Value);
    }
}

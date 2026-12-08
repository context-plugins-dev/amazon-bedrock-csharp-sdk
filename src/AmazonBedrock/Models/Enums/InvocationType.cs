using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether the agent is invoking an action group or a knowledge base.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InvocationType>))]
public sealed class InvocationType : OpenStringEnum<InvocationType>
{
    private InvocationType(string value) : base(value)
    {
    }

    public static readonly InvocationType ActionGroup = new("ACTION_GROUP");

    public static readonly InvocationType KnowledgeBase = new("KNOWLEDGE_BASE");

    public static readonly InvocationType Finish = new("FINISH");

    public static readonly InvocationType ActionGroupCodeInterpreter = new("ACTION_GROUP_CODE_INTERPRETER");

    public static readonly InvocationType AgentCollaborator = new("AGENT_COLLABORATOR");

    public TResult Match<TResult>(Func<TResult> onActionGroup,
        Func<TResult> onKnowledgeBase,
        Func<TResult> onFinish,
        Func<TResult> onActionGroupCodeInterpreter,
        Func<TResult> onAgentCollaborator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ActionGroup => onActionGroup(),
            _ when this == KnowledgeBase => onKnowledgeBase(),
            _ when this == Finish => onFinish(),
            _ when this == ActionGroupCodeInterpreter => onActionGroupCodeInterpreter(),
            _ when this == AgentCollaborator => onAgentCollaborator(),
            _ => otherwise(Value)
        };

    public void Match(Action onActionGroup,
        Action onKnowledgeBase,
        Action onFinish,
        Action onActionGroupCodeInterpreter,
        Action onAgentCollaborator,
        Action<string> otherwise)
    {
        if (this == ActionGroup) onActionGroup();
        else if (this == KnowledgeBase) onKnowledgeBase();
        else if (this == Finish) onFinish();
        else if (this == ActionGroupCodeInterpreter) onActionGroupCodeInterpreter();
        else if (this == AgentCollaborator) onAgentCollaborator();
        else otherwise(Value);
    }
}

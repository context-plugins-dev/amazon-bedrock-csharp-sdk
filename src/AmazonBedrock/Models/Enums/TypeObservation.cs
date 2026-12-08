using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies what kind of information the agent returns in the observation. The following values are possible. ACTION_GROUP – The agent returns the result of an action group. KNOWLEDGE_BASE – The agent returns information from a knowledge base. FINISH – The agent returns a final response to the user with no follow-up. ASK_USER – The agent asks the user a question. REPROMPT – The agent prompts the user again for the same information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeObservation>))]
public sealed class TypeObservation : OpenStringEnum<TypeObservation>
{
    private TypeObservation(string value) : base(value)
    {
    }

    public static readonly TypeObservation ActionGroup = new("ACTION_GROUP");

    public static readonly TypeObservation AgentCollaborator = new("AGENT_COLLABORATOR");

    public static readonly TypeObservation KnowledgeBase = new("KNOWLEDGE_BASE");

    public static readonly TypeObservation Finish = new("FINISH");

    public static readonly TypeObservation AskUser = new("ASK_USER");

    public static readonly TypeObservation Reprompt = new("REPROMPT");

    public TResult Match<TResult>(Func<TResult> onActionGroup,
        Func<TResult> onAgentCollaborator,
        Func<TResult> onKnowledgeBase,
        Func<TResult> onFinish,
        Func<TResult> onAskUser,
        Func<TResult> onReprompt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ActionGroup => onActionGroup(),
            _ when this == AgentCollaborator => onAgentCollaborator(),
            _ when this == KnowledgeBase => onKnowledgeBase(),
            _ when this == Finish => onFinish(),
            _ when this == AskUser => onAskUser(),
            _ when this == Reprompt => onReprompt(),
            _ => otherwise(Value)
        };

    public void Match(Action onActionGroup,
        Action onAgentCollaborator,
        Action onKnowledgeBase,
        Action onFinish,
        Action onAskUser,
        Action onReprompt,
        Action<string> otherwise)
    {
        if (this == ActionGroup) onActionGroup();
        else if (this == AgentCollaborator) onAgentCollaborator();
        else if (this == KnowledgeBase) onKnowledgeBase();
        else if (this == Finish) onFinish();
        else if (this == AskUser) onAskUser();
        else if (this == Reprompt) onReprompt();
        else otherwise(Value);
    }
}

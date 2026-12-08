using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the node that the output is from.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NodeTypeFlowOutputEvent>))]
public sealed class NodeTypeFlowOutputEvent : OpenStringEnum<NodeTypeFlowOutputEvent>
{
    private NodeTypeFlowOutputEvent(string value) : base(value)
    {
    }

    public static readonly NodeTypeFlowOutputEvent FlowInputNode = new("FlowInputNode");

    public static readonly NodeTypeFlowOutputEvent FlowOutputNode = new("FlowOutputNode");

    public static readonly NodeTypeFlowOutputEvent LambdaFunctionNode = new("LambdaFunctionNode");

    public static readonly NodeTypeFlowOutputEvent KnowledgeBaseNode = new("KnowledgeBaseNode");

    public static readonly NodeTypeFlowOutputEvent PromptNode = new("PromptNode");

    public static readonly NodeTypeFlowOutputEvent ConditionNode = new("ConditionNode");

    public static readonly NodeTypeFlowOutputEvent LexNode = new("LexNode");

    public TResult Match<TResult>(Func<TResult> onFlowInputNode,
        Func<TResult> onFlowOutputNode,
        Func<TResult> onLambdaFunctionNode,
        Func<TResult> onKnowledgeBaseNode,
        Func<TResult> onPromptNode,
        Func<TResult> onConditionNode,
        Func<TResult> onLexNode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FlowInputNode => onFlowInputNode(),
            _ when this == FlowOutputNode => onFlowOutputNode(),
            _ when this == LambdaFunctionNode => onLambdaFunctionNode(),
            _ when this == KnowledgeBaseNode => onKnowledgeBaseNode(),
            _ when this == PromptNode => onPromptNode(),
            _ when this == ConditionNode => onConditionNode(),
            _ when this == LexNode => onLexNode(),
            _ => otherwise(Value)
        };

    public void Match(Action onFlowInputNode,
        Action onFlowOutputNode,
        Action onLambdaFunctionNode,
        Action onKnowledgeBaseNode,
        Action onPromptNode,
        Action onConditionNode,
        Action onLexNode,
        Action<string> otherwise)
    {
        if (this == FlowInputNode) onFlowInputNode();
        else if (this == FlowOutputNode) onFlowOutputNode();
        else if (this == LambdaFunctionNode) onLambdaFunctionNode();
        else if (this == KnowledgeBaseNode) onKnowledgeBaseNode();
        else if (this == PromptNode) onPromptNode();
        else if (this == ConditionNode) onConditionNode();
        else if (this == LexNode) onLexNode();
        else otherwise(Value);
    }
}

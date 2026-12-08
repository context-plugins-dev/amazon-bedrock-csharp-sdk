using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the node in the flow that is requesting the input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NodeType>))]
public sealed class NodeType : OpenStringEnum<NodeType>
{
    private NodeType(string value) : base(value)
    {
    }

    public static readonly NodeType FlowInputNode = new("FlowInputNode");

    public static readonly NodeType FlowOutputNode = new("FlowOutputNode");

    public static readonly NodeType LambdaFunctionNode = new("LambdaFunctionNode");

    public static readonly NodeType KnowledgeBaseNode = new("KnowledgeBaseNode");

    public static readonly NodeType PromptNode = new("PromptNode");

    public static readonly NodeType ConditionNode = new("ConditionNode");

    public static readonly NodeType LexNode = new("LexNode");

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

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of validation issue encountered in the flow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFlowValidation>))]
public sealed class TypeFlowValidation : OpenStringEnum<TypeFlowValidation>
{
    private TypeFlowValidation(string value) : base(value)
    {
    }

    public static readonly TypeFlowValidation CyclicConnection = new("CyclicConnection");

    public static readonly TypeFlowValidation DuplicateConnections = new("DuplicateConnections");

    public static readonly TypeFlowValidation DuplicateConditionExpression = new("DuplicateConditionExpression");

    public static readonly TypeFlowValidation UnreachableNode = new("UnreachableNode");

    public static readonly TypeFlowValidation UnknownConnectionSource = new("UnknownConnectionSource");

    public static readonly TypeFlowValidation UnknownConnectionSourceOutput = new("UnknownConnectionSourceOutput");

    public static readonly TypeFlowValidation UnknownConnectionTarget = new("UnknownConnectionTarget");

    public static readonly TypeFlowValidation UnknownConnectionTargetInput = new("UnknownConnectionTargetInput");

    public static readonly TypeFlowValidation UnknownConnectionCondition = new("UnknownConnectionCondition");

    public static readonly TypeFlowValidation MalformedConditionExpression = new("MalformedConditionExpression");

    public static readonly TypeFlowValidation MalformedNodeInputExpression = new("MalformedNodeInputExpression");

    public static readonly TypeFlowValidation MismatchedNodeInputType = new("MismatchedNodeInputType");

    public static readonly TypeFlowValidation MismatchedNodeOutputType = new("MismatchedNodeOutputType");

    public static readonly TypeFlowValidation IncompatibleConnectionDataType = new("IncompatibleConnectionDataType");

    public static readonly TypeFlowValidation MissingConnectionConfiguration = new("MissingConnectionConfiguration");

    public static readonly TypeFlowValidation MissingDefaultCondition = new("MissingDefaultCondition");

    public static readonly TypeFlowValidation MissingEndingNodes = new("MissingEndingNodes");

    public static readonly TypeFlowValidation MissingNodeConfiguration = new("MissingNodeConfiguration");

    public static readonly TypeFlowValidation MissingNodeInput = new("MissingNodeInput");

    public static readonly TypeFlowValidation MissingNodeOutput = new("MissingNodeOutput");

    public static readonly TypeFlowValidation MissingStartingNodes = new("MissingStartingNodes");

    public static readonly TypeFlowValidation MultipleNodeInputConnections = new("MultipleNodeInputConnections");

    public static readonly TypeFlowValidation UnfulfilledNodeInput = new("UnfulfilledNodeInput");

    public static readonly TypeFlowValidation UnsatisfiedConnectionConditions = new("UnsatisfiedConnectionConditions");

    public static readonly TypeFlowValidation Unspecified = new("Unspecified");

    public static readonly TypeFlowValidation UnknownNodeInput = new("UnknownNodeInput");

    public static readonly TypeFlowValidation UnknownNodeOutput = new("UnknownNodeOutput");

    public static readonly TypeFlowValidation MissingLoopInputNode = new("MissingLoopInputNode");

    public static readonly TypeFlowValidation MissingLoopControllerNode = new("MissingLoopControllerNode");

    public static readonly TypeFlowValidation MultipleLoopInputNodes = new("MultipleLoopInputNodes");

    public static readonly TypeFlowValidation MultipleLoopControllerNodes = new("MultipleLoopControllerNodes");

    public static readonly TypeFlowValidation LoopIncompatibleNodeType = new("LoopIncompatibleNodeType");

    public static readonly TypeFlowValidation InvalidLoopBoundary = new("InvalidLoopBoundary");

    public TResult Match<TResult>(Func<TResult> onCyclicConnection,
        Func<TResult> onDuplicateConnections,
        Func<TResult> onDuplicateConditionExpression,
        Func<TResult> onUnreachableNode,
        Func<TResult> onUnknownConnectionSource,
        Func<TResult> onUnknownConnectionSourceOutput,
        Func<TResult> onUnknownConnectionTarget,
        Func<TResult> onUnknownConnectionTargetInput,
        Func<TResult> onUnknownConnectionCondition,
        Func<TResult> onMalformedConditionExpression,
        Func<TResult> onMalformedNodeInputExpression,
        Func<TResult> onMismatchedNodeInputType,
        Func<TResult> onMismatchedNodeOutputType,
        Func<TResult> onIncompatibleConnectionDataType,
        Func<TResult> onMissingConnectionConfiguration,
        Func<TResult> onMissingDefaultCondition,
        Func<TResult> onMissingEndingNodes,
        Func<TResult> onMissingNodeConfiguration,
        Func<TResult> onMissingNodeInput,
        Func<TResult> onMissingNodeOutput,
        Func<TResult> onMissingStartingNodes,
        Func<TResult> onMultipleNodeInputConnections,
        Func<TResult> onUnfulfilledNodeInput,
        Func<TResult> onUnsatisfiedConnectionConditions,
        Func<TResult> onUnspecified,
        Func<TResult> onUnknownNodeInput,
        Func<TResult> onUnknownNodeOutput,
        Func<TResult> onMissingLoopInputNode,
        Func<TResult> onMissingLoopControllerNode,
        Func<TResult> onMultipleLoopInputNodes,
        Func<TResult> onMultipleLoopControllerNodes,
        Func<TResult> onLoopIncompatibleNodeType,
        Func<TResult> onInvalidLoopBoundary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CyclicConnection => onCyclicConnection(),
            _ when this == DuplicateConnections => onDuplicateConnections(),
            _ when this == DuplicateConditionExpression => onDuplicateConditionExpression(),
            _ when this == UnreachableNode => onUnreachableNode(),
            _ when this == UnknownConnectionSource => onUnknownConnectionSource(),
            _ when this == UnknownConnectionSourceOutput => onUnknownConnectionSourceOutput(),
            _ when this == UnknownConnectionTarget => onUnknownConnectionTarget(),
            _ when this == UnknownConnectionTargetInput => onUnknownConnectionTargetInput(),
            _ when this == UnknownConnectionCondition => onUnknownConnectionCondition(),
            _ when this == MalformedConditionExpression => onMalformedConditionExpression(),
            _ when this == MalformedNodeInputExpression => onMalformedNodeInputExpression(),
            _ when this == MismatchedNodeInputType => onMismatchedNodeInputType(),
            _ when this == MismatchedNodeOutputType => onMismatchedNodeOutputType(),
            _ when this == IncompatibleConnectionDataType => onIncompatibleConnectionDataType(),
            _ when this == MissingConnectionConfiguration => onMissingConnectionConfiguration(),
            _ when this == MissingDefaultCondition => onMissingDefaultCondition(),
            _ when this == MissingEndingNodes => onMissingEndingNodes(),
            _ when this == MissingNodeConfiguration => onMissingNodeConfiguration(),
            _ when this == MissingNodeInput => onMissingNodeInput(),
            _ when this == MissingNodeOutput => onMissingNodeOutput(),
            _ when this == MissingStartingNodes => onMissingStartingNodes(),
            _ when this == MultipleNodeInputConnections => onMultipleNodeInputConnections(),
            _ when this == UnfulfilledNodeInput => onUnfulfilledNodeInput(),
            _ when this == UnsatisfiedConnectionConditions => onUnsatisfiedConnectionConditions(),
            _ when this == Unspecified => onUnspecified(),
            _ when this == UnknownNodeInput => onUnknownNodeInput(),
            _ when this == UnknownNodeOutput => onUnknownNodeOutput(),
            _ when this == MissingLoopInputNode => onMissingLoopInputNode(),
            _ when this == MissingLoopControllerNode => onMissingLoopControllerNode(),
            _ when this == MultipleLoopInputNodes => onMultipleLoopInputNodes(),
            _ when this == MultipleLoopControllerNodes => onMultipleLoopControllerNodes(),
            _ when this == LoopIncompatibleNodeType => onLoopIncompatibleNodeType(),
            _ when this == InvalidLoopBoundary => onInvalidLoopBoundary(),
            _ => otherwise(Value)
        };

    public void Match(Action onCyclicConnection,
        Action onDuplicateConnections,
        Action onDuplicateConditionExpression,
        Action onUnreachableNode,
        Action onUnknownConnectionSource,
        Action onUnknownConnectionSourceOutput,
        Action onUnknownConnectionTarget,
        Action onUnknownConnectionTargetInput,
        Action onUnknownConnectionCondition,
        Action onMalformedConditionExpression,
        Action onMalformedNodeInputExpression,
        Action onMismatchedNodeInputType,
        Action onMismatchedNodeOutputType,
        Action onIncompatibleConnectionDataType,
        Action onMissingConnectionConfiguration,
        Action onMissingDefaultCondition,
        Action onMissingEndingNodes,
        Action onMissingNodeConfiguration,
        Action onMissingNodeInput,
        Action onMissingNodeOutput,
        Action onMissingStartingNodes,
        Action onMultipleNodeInputConnections,
        Action onUnfulfilledNodeInput,
        Action onUnsatisfiedConnectionConditions,
        Action onUnspecified,
        Action onUnknownNodeInput,
        Action onUnknownNodeOutput,
        Action onMissingLoopInputNode,
        Action onMissingLoopControllerNode,
        Action onMultipleLoopInputNodes,
        Action onMultipleLoopControllerNodes,
        Action onLoopIncompatibleNodeType,
        Action onInvalidLoopBoundary,
        Action<string> otherwise)
    {
        if (this == CyclicConnection) onCyclicConnection();
        else if (this == DuplicateConnections) onDuplicateConnections();
        else if (this == DuplicateConditionExpression) onDuplicateConditionExpression();
        else if (this == UnreachableNode) onUnreachableNode();
        else if (this == UnknownConnectionSource) onUnknownConnectionSource();
        else if (this == UnknownConnectionSourceOutput) onUnknownConnectionSourceOutput();
        else if (this == UnknownConnectionTarget) onUnknownConnectionTarget();
        else if (this == UnknownConnectionTargetInput) onUnknownConnectionTargetInput();
        else if (this == UnknownConnectionCondition) onUnknownConnectionCondition();
        else if (this == MalformedConditionExpression) onMalformedConditionExpression();
        else if (this == MalformedNodeInputExpression) onMalformedNodeInputExpression();
        else if (this == MismatchedNodeInputType) onMismatchedNodeInputType();
        else if (this == MismatchedNodeOutputType) onMismatchedNodeOutputType();
        else if (this == IncompatibleConnectionDataType) onIncompatibleConnectionDataType();
        else if (this == MissingConnectionConfiguration) onMissingConnectionConfiguration();
        else if (this == MissingDefaultCondition) onMissingDefaultCondition();
        else if (this == MissingEndingNodes) onMissingEndingNodes();
        else if (this == MissingNodeConfiguration) onMissingNodeConfiguration();
        else if (this == MissingNodeInput) onMissingNodeInput();
        else if (this == MissingNodeOutput) onMissingNodeOutput();
        else if (this == MissingStartingNodes) onMissingStartingNodes();
        else if (this == MultipleNodeInputConnections) onMultipleNodeInputConnections();
        else if (this == UnfulfilledNodeInput) onUnfulfilledNodeInput();
        else if (this == UnsatisfiedConnectionConditions) onUnsatisfiedConnectionConditions();
        else if (this == Unspecified) onUnspecified();
        else if (this == UnknownNodeInput) onUnknownNodeInput();
        else if (this == UnknownNodeOutput) onUnknownNodeOutput();
        else if (this == MissingLoopInputNode) onMissingLoopInputNode();
        else if (this == MissingLoopControllerNode) onMissingLoopControllerNode();
        else if (this == MultipleLoopInputNodes) onMultipleLoopInputNodes();
        else if (this == MultipleLoopControllerNodes) onMultipleLoopControllerNodes();
        else if (this == LoopIncompatibleNodeType) onLoopIncompatibleNodeType();
        else if (this == InvalidLoopBoundary) onInvalidLoopBoundary();
        else otherwise(Value);
    }
}

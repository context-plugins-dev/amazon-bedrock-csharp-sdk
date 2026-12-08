using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record FlowValidationDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cyclicConnection")]
    public CyclicConnectionFlowValidationDetails? CyclicConnection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duplicateConnections")]
    public DuplicateConnectionsFlowValidationDetails? DuplicateConnections { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duplicateConditionExpression")]
    public DuplicateConditionExpressionFlowValidationDetails? DuplicateConditionExpression { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unreachableNode")]
    public UnreachableNodeFlowValidationDetails? UnreachableNode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unknownConnectionSource")]
    public UnknownConnectionSourceFlowValidationDetails? UnknownConnectionSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unknownConnectionSourceOutput")]
    public UnknownConnectionSourceOutputFlowValidationDetails? UnknownConnectionSourceOutput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unknownConnectionTarget")]
    public UnknownConnectionTargetFlowValidationDetails? UnknownConnectionTarget { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unknownConnectionTargetInput")]
    public UnknownConnectionTargetInputFlowValidationDetails? UnknownConnectionTargetInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unknownConnectionCondition")]
    public UnknownConnectionConditionFlowValidationDetails? UnknownConnectionCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("malformedConditionExpression")]
    public MalformedConditionExpressionFlowValidationDetails? MalformedConditionExpression { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("malformedNodeInputExpression")]
    public MalformedNodeInputExpressionFlowValidationDetails? MalformedNodeInputExpression { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mismatchedNodeInputType")]
    public MismatchedNodeInputTypeFlowValidationDetails? MismatchedNodeInputType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mismatchedNodeOutputType")]
    public MismatchedNodeOutputTypeFlowValidationDetails? MismatchedNodeOutputType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incompatibleConnectionDataType")]
    public IncompatibleConnectionDataTypeFlowValidationDetails? IncompatibleConnectionDataType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingConnectionConfiguration")]
    public MissingConnectionConfigurationFlowValidationDetails? MissingConnectionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingDefaultCondition")]
    public MissingDefaultConditionFlowValidationDetails? MissingDefaultCondition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingEndingNodes")]
    public IReadOnlyDictionary<string, JsonElement>? MissingEndingNodes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingNodeConfiguration")]
    public MissingNodeConfigurationFlowValidationDetails? MissingNodeConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingNodeInput")]
    public MissingNodeInputFlowValidationDetails? MissingNodeInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingNodeOutput")]
    public MissingNodeOutputFlowValidationDetails? MissingNodeOutput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingStartingNodes")]
    public IReadOnlyDictionary<string, JsonElement>? MissingStartingNodes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multipleNodeInputConnections")]
    public MultipleNodeInputConnectionsFlowValidationDetails? MultipleNodeInputConnections { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unfulfilledNodeInput")]
    public UnfulfilledNodeInputFlowValidationDetails? UnfulfilledNodeInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsatisfiedConnectionConditions")]
    public UnsatisfiedConnectionConditionsFlowValidationDetails? UnsatisfiedConnectionConditions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unspecified")]
    public IReadOnlyDictionary<string, JsonElement>? Unspecified
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unknownNodeInput")]
    public UnknownNodeInputFlowValidationDetails? UnknownNodeInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unknownNodeOutput")]
    public UnknownNodeOutputFlowValidationDetails? UnknownNodeOutput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingLoopInputNode")]
    public MissingLoopInputNodeFlowValidationDetails? MissingLoopInputNode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missingLoopControllerNode")]
    public MissingLoopControllerNodeFlowValidationDetails? MissingLoopControllerNode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multipleLoopInputNodes")]
    public MultipleLoopInputNodesFlowValidationDetails? MultipleLoopInputNodes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multipleLoopControllerNodes")]
    public MultipleLoopControllerNodesFlowValidationDetails? MultipleLoopControllerNodes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loopIncompatibleNodeType")]
    public LoopIncompatibleNodeTypeFlowValidationDetails? LoopIncompatibleNodeType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invalidLoopBoundary")]
    public InvalidLoopBoundaryFlowValidationDetails? InvalidLoopBoundary { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowValidationDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CyclicConnection.ValueEquals(other.CyclicConnection)
            && DuplicateConnections.ValueEquals(other.DuplicateConnections)
            && DuplicateConditionExpression.ValueEquals(other.DuplicateConditionExpression)
            && UnreachableNode.ValueEquals(other.UnreachableNode)
            && UnknownConnectionSource.ValueEquals(other.UnknownConnectionSource)
            && UnknownConnectionSourceOutput.ValueEquals(other.UnknownConnectionSourceOutput)
            && UnknownConnectionTarget.ValueEquals(other.UnknownConnectionTarget)
            && UnknownConnectionTargetInput.ValueEquals(other.UnknownConnectionTargetInput)
            && UnknownConnectionCondition.ValueEquals(other.UnknownConnectionCondition)
            && MalformedConditionExpression.ValueEquals(other.MalformedConditionExpression)
            && MalformedNodeInputExpression.ValueEquals(other.MalformedNodeInputExpression)
            && MismatchedNodeInputType.ValueEquals(other.MismatchedNodeInputType)
            && MismatchedNodeOutputType.ValueEquals(other.MismatchedNodeOutputType)
            && IncompatibleConnectionDataType.ValueEquals(other.IncompatibleConnectionDataType)
            && MissingConnectionConfiguration.ValueEquals(other.MissingConnectionConfiguration)
            && MissingDefaultCondition.ValueEquals(other.MissingDefaultCondition)
            && MissingEndingNodes.ValueEquals(other.MissingEndingNodes)
            && MissingNodeConfiguration.ValueEquals(other.MissingNodeConfiguration)
            && MissingNodeInput.ValueEquals(other.MissingNodeInput)
            && MissingNodeOutput.ValueEquals(other.MissingNodeOutput)
            && MissingStartingNodes.ValueEquals(other.MissingStartingNodes)
            && MultipleNodeInputConnections.ValueEquals(other.MultipleNodeInputConnections)
            && UnfulfilledNodeInput.ValueEquals(other.UnfulfilledNodeInput)
            && UnsatisfiedConnectionConditions.ValueEquals(other.UnsatisfiedConnectionConditions)
            && Unspecified.ValueEquals(other.Unspecified)
            && UnknownNodeInput.ValueEquals(other.UnknownNodeInput)
            && UnknownNodeOutput.ValueEquals(other.UnknownNodeOutput)
            && MissingLoopInputNode.ValueEquals(other.MissingLoopInputNode)
            && MissingLoopControllerNode.ValueEquals(other.MissingLoopControllerNode)
            && MultipleLoopInputNodes.ValueEquals(other.MultipleLoopInputNodes)
            && MultipleLoopControllerNodes.ValueEquals(other.MultipleLoopControllerNodes)
            && LoopIncompatibleNodeType.ValueEquals(other.LoopIncompatibleNodeType)
            && InvalidLoopBoundary.ValueEquals(other.InvalidLoopBoundary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CyclicConnection);
        hash.AddValue(DuplicateConnections);
        hash.AddValue(DuplicateConditionExpression);
        hash.AddValue(UnreachableNode);
        hash.AddValue(UnknownConnectionSource);
        hash.AddValue(UnknownConnectionSourceOutput);
        hash.AddValue(UnknownConnectionTarget);
        hash.AddValue(UnknownConnectionTargetInput);
        hash.AddValue(UnknownConnectionCondition);
        hash.AddValue(MalformedConditionExpression);
        hash.AddValue(MalformedNodeInputExpression);
        hash.AddValue(MismatchedNodeInputType);
        hash.AddValue(MismatchedNodeOutputType);
        hash.AddValue(IncompatibleConnectionDataType);
        hash.AddValue(MissingConnectionConfiguration);
        hash.AddValue(MissingDefaultCondition);
        hash.AddValue(MissingEndingNodes);
        hash.AddValue(MissingNodeConfiguration);
        hash.AddValue(MissingNodeInput);
        hash.AddValue(MissingNodeOutput);
        hash.AddValue(MissingStartingNodes);
        hash.AddValue(MultipleNodeInputConnections);
        hash.AddValue(UnfulfilledNodeInput);
        hash.AddValue(UnsatisfiedConnectionConditions);
        hash.AddValue(Unspecified);
        hash.AddValue(UnknownNodeInput);
        hash.AddValue(UnknownNodeOutput);
        hash.AddValue(MissingLoopInputNode);
        hash.AddValue(MissingLoopControllerNode);
        hash.AddValue(MultipleLoopInputNodes);
        hash.AddValue(MultipleLoopControllerNodes);
        hash.AddValue(LoopIncompatibleNodeType);
        hash.AddValue(InvalidLoopBoundary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

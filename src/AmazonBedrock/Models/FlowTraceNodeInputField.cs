using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record FlowTraceNodeInputField
{
    /// <summary>
    /// The name of the node input.
    /// </summary>
    [JsonPropertyName("nodeInputName")]
    public required string NodeInputName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("content")]
    public required FlowTraceNodeInputContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public FlowTraceNodeInputSource? Source { get; init; }

    /// <summary>
    /// The data type of the input field for compatibility validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeFlowTraceNodeInputField? Type { get; init; }

    /// <summary>
    /// The category of the input field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public Category? Category { get; init; }

    /// <summary>
    /// The execution path through nested nodes like iterators and loops.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionChain")]
    public IReadOnlyList<FlowTraceNodeInputExecutionChainItem>? ExecutionChain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowTraceNodeInputField? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodeInputName.ValueEquals(other.NodeInputName)
            && Content.ValueEquals(other.Content)
            && Source.ValueEquals(other.Source)
            && Type.ValueEquals(other.Type)
            && Category.ValueEquals(other.Category)
            && ExecutionChain.ValueEquals(other.ExecutionChain)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodeInputName);
        hash.AddValue(Content);
        hash.AddValue(Source);
        hash.AddValue(Type);
        hash.AddValue(Category);
        hash.AddValue(ExecutionChain);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

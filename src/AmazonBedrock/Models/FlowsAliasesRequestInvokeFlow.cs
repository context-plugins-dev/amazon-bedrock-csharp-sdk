using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowsAliasesRequestInvokeFlow
{
    /// <summary>
    /// A list of objects, each containing information about an input into the flow.
    /// </summary>
    [JsonPropertyName("inputs")]
    public required IReadOnlyList<FlowInput> Inputs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to return the trace for the flow or not. Traces track inputs and outputs for nodes in the flow. For more information, see Track each step in your prompt flow by viewing its trace in Amazon Bedrock.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableTrace")]
    public bool? EnableTrace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelPerformanceConfiguration")]
    public ModelPerformanceConfiguration? ModelPerformanceConfiguration { get; init; }

    /// <summary>
    /// The unique identifier for the current flow execution. If you don't provide a value, Amazon Bedrock creates the identifier for you.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionId")]
    public string? ExecutionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowsAliasesRequestInvokeFlow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Inputs.ValueEquals(other.Inputs)
            && EnableTrace.ValueEquals(other.EnableTrace)
            && ModelPerformanceConfiguration.ValueEquals(other.ModelPerformanceConfiguration)
            && ExecutionId.ValueEquals(other.ExecutionId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Inputs);
        hash.AddValue(EnableTrace);
        hash.AddValue(ModelPerformanceConfiguration);
        hash.AddValue(ExecutionId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

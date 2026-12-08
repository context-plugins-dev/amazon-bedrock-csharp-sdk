using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowsAliasesExecutionsRequest
{
    /// <summary>
    /// The unique name for the flow execution. If you don't provide one, a system-generated name is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowExecutionName")]
    public string? FlowExecutionName { get; init; }

    /// <summary>
    /// The input data required for the flow execution. This must match the input schema defined in the flow.
    /// </summary>
    [JsonPropertyName("inputs")]
    public required IReadOnlyList<FlowInput> Inputs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelPerformanceConfiguration")]
    public ModelPerformanceConfiguration? ModelPerformanceConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowsAliasesExecutionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowExecutionName.ValueEquals(other.FlowExecutionName)
            && Inputs.ValueEquals(other.Inputs)
            && ModelPerformanceConfiguration.ValueEquals(other.ModelPerformanceConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowExecutionName);
        hash.AddValue(Inputs);
        hash.AddValue(ModelPerformanceConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record FlowNodeAmazonBedrockVersionsApi
{
    /// <summary>
    /// A name for the node.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of node. This value must match the name of the key that you provide in the configuration you provide in the FlowNodeConfiguration field.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeFlowNode Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public FlowNodeConfiguration? Configuration { get; init; }

    /// <summary>
    /// An array of objects, each of which contains information about an input into the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputs")]
    public IReadOnlyList<FlowNodeInput>? Inputs { get; init; }

    /// <summary>
    /// A list of objects, each of which contains information about an output from the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputs")]
    public IReadOnlyList<FlowNodeOutput>? Outputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowNodeAmazonBedrockVersionsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && Configuration.ValueEquals(other.Configuration)
            && Inputs.ValueEquals(other.Inputs)
            && Outputs.ValueEquals(other.Outputs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(Configuration);
        hash.AddValue(Inputs);
        hash.AddValue(Outputs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

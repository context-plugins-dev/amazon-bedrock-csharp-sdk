using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record NodeInputField
{
    /// <summary>
    /// The name of the input field as defined in the node's input schema.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("content")]
    public required NodeExecutionContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public NodeInputSource? Source { get; init; }

    /// <summary>
    /// The data type of the input field for compatibility validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeNodeInputField? Type { get; init; }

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
    public IReadOnlyList<NodeInputExecutionChainItem>? ExecutionChain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NodeInputField? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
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
        hash.AddValue(Name);
        hash.AddValue(Content);
        hash.AddValue(Source);
        hash.AddValue(Type);
        hash.AddValue(Category);
        hash.AddValue(ExecutionChain);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HierarchicalChunkingConfiguration
{
    /// <summary>
    /// Token settings for each layer.
    /// </summary>
    [JsonPropertyName("levelConfigurations")]
    public required IReadOnlyList<HierarchicalChunkingLevelConfiguration> LevelConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of tokens to repeat across chunks in the same layer.
    /// </summary>
    [JsonPropertyName("overlapTokens")]
    public required int OverlapTokens { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HierarchicalChunkingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LevelConfigurations.ValueEquals(other.LevelConfigurations)
            && OverlapTokens.ValueEquals(other.OverlapTokens)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LevelConfigurations);
        hash.AddValue(OverlapTokens);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

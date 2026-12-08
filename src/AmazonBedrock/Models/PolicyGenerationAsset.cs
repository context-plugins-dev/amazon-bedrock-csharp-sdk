using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PolicyGenerationAsset
{
    /// <summary>
    /// The unique identifier for this generated policy asset within the policy generation request. This ID can be used to reference specific generated policy options when creating actual policies from the generation results.
    /// </summary>
    [JsonPropertyName("policyGenerationAssetId")]
    public required string PolicyGenerationAssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("definition")]
    public PolicyDefinition? Definition { get; init; }

    /// <summary>
    /// The portion of the original natural language input that this generated policy asset addresses. This helps users understand which part of their policy description was translated into this specific Dogwood policy statement, enabling better policy selection and refinement. When a single natural language input describes multiple authorization requirements, the generation process creates separate policy assets for each requirement, with each asset's rawTextFragment showing which requirement it addresses. Use this mapping to verify that all parts of your natural language input were correctly transla
    /// </summary>
    [JsonPropertyName("rawTextFragment")]
    public required string RawTextFragment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Analysis findings and insights related to this specific generated policy asset. These findings may include validation results, potential issues, or recommendations for improvement to help users evaluate the quality and appropriateness of the generated policy.
    /// </summary>
    [JsonPropertyName("findings")]
    public required IReadOnlyList<Finding> Findings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PolicyGenerationAsset? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyGenerationAssetId.ValueEquals(other.PolicyGenerationAssetId)
            && Definition.ValueEquals(other.Definition)
            && RawTextFragment.ValueEquals(other.RawTextFragment)
            && Findings.ValueEquals(other.Findings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyGenerationAssetId);
        hash.AddValue(Definition);
        hash.AddValue(RawTextFragment);
        hash.AddValue(Findings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

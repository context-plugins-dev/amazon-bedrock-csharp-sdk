using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailContentPolicyConfig
{
    /// <summary>
    /// Contains the type of the content filter and how strongly it should apply to prompts and model responses.
    /// </summary>
    [JsonPropertyName("filtersConfig")]
    public required IReadOnlyList<GuardrailContentFilterConfig> FiltersConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tierConfig")]
    public GuardrailContentFiltersTierConfig? TierConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailContentPolicyConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FiltersConfig.ValueEquals(other.FiltersConfig)
            && TierConfig.ValueEquals(other.TierConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FiltersConfig);
        hash.AddValue(TierConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

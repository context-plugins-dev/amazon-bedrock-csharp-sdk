using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AbTestEvaluationConfig
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of a single online evaluation configuration to use for both variants.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onlineEvaluationConfigArn")]
    public string? OnlineEvaluationConfigArn { get; init; }

    /// <summary>
    /// Per-variant online evaluation configurations, allowing different evaluation settings for each variant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("perVariantOnlineEvaluationConfig")]
    public IReadOnlyList<PerVariantOnlineEvaluationConfig>? PerVariantOnlineEvaluationConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AbTestEvaluationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OnlineEvaluationConfigArn.ValueEquals(other.OnlineEvaluationConfigArn)
            && PerVariantOnlineEvaluationConfig.ValueEquals(other.PerVariantOnlineEvaluationConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OnlineEvaluationConfigArn);
        hash.AddValue(PerVariantOnlineEvaluationConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

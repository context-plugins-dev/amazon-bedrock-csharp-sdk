using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailSensitiveInformationPolicyConfig
{
    /// <summary>
    /// A list of PII entities to configure to the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("piiEntitiesConfig")]
    public IReadOnlyList<GuardrailPiiEntityConfig>? PiiEntitiesConfig { get; init; }

    /// <summary>
    /// A list of regular expressions to configure to the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regexesConfig")]
    public IReadOnlyList<GuardrailRegexConfig>? RegexesConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailSensitiveInformationPolicyConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PiiEntitiesConfig.ValueEquals(other.PiiEntitiesConfig)
            && RegexesConfig.ValueEquals(other.RegexesConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PiiEntitiesConfig);
        hash.AddValue(RegexesConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

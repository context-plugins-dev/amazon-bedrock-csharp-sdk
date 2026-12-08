using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeGuardrailSensitiveInformationPolicyAssessment
{
    /// <summary>
    /// The details of the PII entities used in the sensitive policy assessment for the Guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("piiEntities")]
    public IReadOnlyList<BedrockAgentRuntimeGuardrailPiiEntityFilter>? PiiEntities { get; init; }

    /// <summary>
    /// The details of the regexes used in the sensitive policy assessment for the Guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regexes")]
    public IReadOnlyList<BedrockAgentRuntimeGuardrailRegexFilter>? Regexes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeGuardrailSensitiveInformationPolicyAssessment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PiiEntities.ValueEquals(other.PiiEntities)
            && Regexes.ValueEquals(other.Regexes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PiiEntities);
        hash.AddValue(Regexes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

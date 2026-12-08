using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailSensitiveInformationPolicyAssessment
{
    /// <summary>
    /// The PII entities in the assessment.
    /// </summary>
    [JsonPropertyName("piiEntities")]
    public required IReadOnlyList<GuardrailPiiEntityFilter> PiiEntities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The regex queries in the assessment.
    /// </summary>
    [JsonPropertyName("regexes")]
    public required IReadOnlyList<GuardrailRegexFilter> Regexes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailSensitiveInformationPolicyAssessment? other)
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

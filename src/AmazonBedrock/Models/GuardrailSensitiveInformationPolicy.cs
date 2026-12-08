using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailSensitiveInformationPolicy
{
    /// <summary>
    /// The list of PII entities configured for the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("piiEntities")]
    public IReadOnlyList<GuardrailPiiEntity>? PiiEntities { get; init; }

    /// <summary>
    /// The list of regular expressions configured for the guardrail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regexes")]
    public IReadOnlyList<GuardrailRegex>? Regexes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailSensitiveInformationPolicy? other)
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

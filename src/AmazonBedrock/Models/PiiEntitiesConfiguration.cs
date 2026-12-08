using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PiiEntitiesConfiguration
{
    /// <summary>
    /// Types of PII entities to detect
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("piiEntityTypes")]
    public IReadOnlyList<PiiEntityType>? PiiEntityTypes { get; init; }

    /// <summary>
    /// Mode for redacting detected PII
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redactionMaskMode")]
    public RedactionMaskMode? RedactionMaskMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PiiEntitiesConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PiiEntityTypes.ValueEquals(other.PiiEntityTypes)
            && RedactionMaskMode.ValueEquals(other.RedactionMaskMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PiiEntityTypes);
        hash.AddValue(RedactionMaskMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

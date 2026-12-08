using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ModelEnforcement
{
    /// <summary>
    /// Models to enforce the guardrail on.
    /// </summary>
    [JsonPropertyName("includedModels")]
    public required IReadOnlyList<string> IncludedModels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Models to exclude from enforcement of the guardrail.
    /// </summary>
    [JsonPropertyName("excludedModels")]
    public required IReadOnlyList<string> ExcludedModels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModelEnforcement? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IncludedModels.ValueEquals(other.IncludedModels)
            && ExcludedModels.ValueEquals(other.ExcludedModels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IncludedModels);
        hash.AddValue(ExcludedModels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InterceptorPayloadFilter
{
    /// <summary>
    /// The list of selectors that identify payload fields to exclude from the interceptor input.
    /// </summary>
    [JsonPropertyName("exclude")]
    public required IReadOnlyList<InterceptorPayloadExclusionSelector> Exclude
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InterceptorPayloadFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Exclude.ValueEquals(other.Exclude)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Exclude);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

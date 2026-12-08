using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MatchPaths
{
    /// <summary>
    /// A list of path patterns. The condition is met if the request path matches any of the patterns.
    /// </summary>
    [JsonPropertyName("anyOf")]
    public required IReadOnlyList<string> AnyOf
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MatchPaths? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnyOf.ValueEquals(other.AnyOf)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnyOf);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

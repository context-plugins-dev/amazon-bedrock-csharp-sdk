using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BatchPutLimitEntry
{
    /// <summary>
    /// The unique identifier of the rate limit. If provided, the service uses it for upsert matching against existing rate limits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rateLimitId")]
    public string? RateLimitId { get; init; }

    /// <summary>
    /// An optional human-readable description for this rate limit. If not provided, the rate limit is created without a description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ordered list of dimension key names that define the scope of this rate limit.
    /// </summary>
    [JsonPropertyName("dimensionKeys")]
    public required IReadOnlyList<string> DimensionKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of rule entries that map dimension values to rate configurations.
    /// </summary>
    [JsonPropertyName("entries")]
    public required IReadOnlyList<LimitEntry> Entries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchPutLimitEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RateLimitId.ValueEquals(other.RateLimitId)
            && Description.ValueEquals(other.Description)
            && DimensionKeys.ValueEquals(other.DimensionKeys)
            && Entries.ValueEquals(other.Entries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RateLimitId);
        hash.AddValue(Description);
        hash.AddValue(DimensionKeys);
        hash.AddValue(Entries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

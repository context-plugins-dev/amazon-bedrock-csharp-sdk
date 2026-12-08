using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BatchPutGatewayRateLimitsResponse
{
    /// <summary>
    /// The resulting set of rate limits after the batch operation.
    /// </summary>
    [JsonPropertyName("rateLimits")]
    public required IReadOnlyList<GatewayRateLimitDetail> RateLimits
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchPutGatewayRateLimitsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RateLimits.ValueEquals(other.RateLimits)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RateLimits);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

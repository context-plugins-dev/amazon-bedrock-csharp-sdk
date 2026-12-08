using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GatewaysRateLimitsRequest
{
    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If you don't specify this field, a value is randomly generated for you. If this token matches a previous request, the service ignores the request, but doesn't return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// An optional customer-defined identifier for the rate limit. If not provided, the system generates one.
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
    /// The ordered list of dimension key names that define the scope of this rate limit. Must be unique per gateway—no two rate limits can share the same dimension keys.
    /// </summary>
    [JsonPropertyName("dimensionKeys")]
    public required IReadOnlyList<string> DimensionKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The rule entries that map dimension values to rate configurations.
    /// </summary>
    [JsonPropertyName("entries")]
    public required IReadOnlyList<LimitEntry> Entries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewaysRateLimitsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && RateLimitId.ValueEquals(other.RateLimitId)
            && Description.ValueEquals(other.Description)
            && DimensionKeys.ValueEquals(other.DimensionKeys)
            && Entries.ValueEquals(other.Entries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(RateLimitId);
        hash.AddValue(Description);
        hash.AddValue(DimensionKeys);
        hash.AddValue(Entries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateGatewayRateLimitResponse
{
    /// <summary>
    /// The unique identifier of the created rate limit.
    /// </summary>
    [JsonPropertyName("rateLimitId")]
    public required string RateLimitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the gateway.
    /// </summary>
    [JsonPropertyName("gatewayIdentifier")]
    public required string GatewayIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The human-readable description of the rate limit.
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

    /// <summary>
    /// The current status of the rate limit.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockRateLimitsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the rate limit was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the rate limit was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateGatewayRateLimitResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RateLimitId.ValueEquals(other.RateLimitId)
            && GatewayIdentifier.ValueEquals(other.GatewayIdentifier)
            && Description.ValueEquals(other.Description)
            && DimensionKeys.ValueEquals(other.DimensionKeys)
            && Entries.ValueEquals(other.Entries)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RateLimitId);
        hash.AddValue(GatewayIdentifier);
        hash.AddValue(Description);
        hash.AddValue(DimensionKeys);
        hash.AddValue(Entries);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

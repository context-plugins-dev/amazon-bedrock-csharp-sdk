using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record StickinessConfiguration
{
    /// <summary>
    /// The expression that identifies where to extract the session identifier from the request (for example, $context.header.x-session-id).
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The session stickiness timeout, in seconds. After this duration of inactivity, the session affinity expires. Valid values range from 1 to 86400.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeout")]
    public int? Timeout { get; init; }

    /// <summary>
    /// Additional headers to include in session affinity routing. When set, requests are only considered part of the same session if both the identifier and all composite identifier values match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compositeIdentifier")]
    public IReadOnlyList<string>? CompositeIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StickinessConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifier.ValueEquals(other.Identifier)
            && Timeout.ValueEquals(other.Timeout)
            && CompositeIdentifier.ValueEquals(other.CompositeIdentifier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifier);
        hash.AddValue(Timeout);
        hash.AddValue(CompositeIdentifier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

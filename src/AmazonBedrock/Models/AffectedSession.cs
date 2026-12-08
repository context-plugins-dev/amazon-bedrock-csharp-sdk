using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AffectedSession
{
    /// <summary>
    /// The unique identifier of the affected session.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An explanation of how the failure manifested in this session.
    /// </summary>
    [JsonPropertyName("explanation")]
    public required string Explanation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of fix recommended for this failure.
    /// </summary>
    [JsonPropertyName("fixType")]
    public required string FixType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The specific fix recommendation for this session.
    /// </summary>
    [JsonPropertyName("recommendation")]
    public required string Recommendation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of spans where failures were detected in this session.
    /// </summary>
    [JsonPropertyName("failureSpans")]
    public required IReadOnlyList<FailureSpanDetail> FailureSpans
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AffectedSession? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionId.ValueEquals(other.SessionId)
            && Explanation.ValueEquals(other.Explanation)
            && FixType.ValueEquals(other.FixType)
            && Recommendation.ValueEquals(other.Recommendation)
            && FailureSpans.ValueEquals(other.FailureSpans)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionId);
        hash.AddValue(Explanation);
        hash.AddValue(FixType);
        hash.AddValue(Recommendation);
        hash.AddValue(FailureSpans);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

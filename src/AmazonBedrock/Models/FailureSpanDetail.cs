using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FailureSpanDetail
{
    /// <summary>
    /// The unique identifier of the span where the failure occurred.
    /// </summary>
    [JsonPropertyName("spanId")]
    public required string SpanId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The trace identifier associated with the failure span.
    /// </summary>
    [JsonPropertyName("traceId")]
    public required string TraceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The failure signals detected in this span.
    /// </summary>
    [JsonPropertyName("signals")]
    public required IReadOnlyList<InsightsFailureSignal> Signals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FailureSpanDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SpanId.ValueEquals(other.SpanId)
            && TraceId.ValueEquals(other.TraceId)
            && Signals.ValueEquals(other.Signals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SpanId);
        hash.AddValue(TraceId);
        hash.AddValue(Signals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

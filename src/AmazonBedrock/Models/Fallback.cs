using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Fallback
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerOn")]
    public FallbackTriggers? TriggerOn { get; init; }

    /// <summary>
    /// The maximum time, in milliseconds, from sending the request to the route's target until the first byte of the response body arrives. If the time expires, the gateway abandons the request and treats it as a FIRST_BYTE_TIMEOUT error. If you don't specify a value, no timeout is enforced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstByteTimeoutMilliseconds")]
    public int? FirstByteTimeoutMilliseconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("circuitBreaker")]
    public CircuitBreakerConfiguration? CircuitBreaker { get; init; }

    /// <summary>
    /// The ordered list of fallback targets. The gateway tries each target in order until a response doesn't match that target's triggers, and returns that response to the caller. If every target fails, the gateway returns the last response. You can specify up to two fallback targets. Each combination of target and model, including the route's target, can appear only once.
    /// </summary>
    [JsonPropertyName("targetFallback")]
    public required IReadOnlyList<FallbackTarget> TargetFallback
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Fallback? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TriggerOn.ValueEquals(other.TriggerOn)
            && FirstByteTimeoutMilliseconds.ValueEquals(other.FirstByteTimeoutMilliseconds)
            && CircuitBreaker.ValueEquals(other.CircuitBreaker)
            && TargetFallback.ValueEquals(other.TargetFallback)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TriggerOn);
        hash.AddValue(FirstByteTimeoutMilliseconds);
        hash.AddValue(CircuitBreaker);
        hash.AddValue(TargetFallback);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

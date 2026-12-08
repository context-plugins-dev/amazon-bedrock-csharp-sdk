using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CloudWatchFilterConfig
{
    /// <summary>
    /// A list of specific session IDs to evaluate. If specified, only these sessions are included in the evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionIds")]
    public IReadOnlyList<string>? SessionIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeRange")]
    public SessionFilterConfig? TimeRange { get; init; }

    /// <summary>
    /// A list of session and trace ID pairs that restrict evaluation to specific traces within a session. If specified, only the listed traces are evaluated instead of the entire session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionTraceIds")]
    public IReadOnlyList<SessionTraceIds>? SessionTraceIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudWatchFilterConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionIds.ValueEquals(other.SessionIds)
            && TimeRange.ValueEquals(other.TimeRange)
            && SessionTraceIds.ValueEquals(other.SessionTraceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionIds);
        hash.AddValue(TimeRange);
        hash.AddValue(SessionTraceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

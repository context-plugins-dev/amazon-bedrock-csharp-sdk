using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SessionTraceIds
{
    /// <summary>
    /// The unique identifier of the session that contains the traces to evaluate.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of trace IDs within the session to evaluate.
    /// </summary>
    [JsonPropertyName("traceIds")]
    public required IReadOnlyList<string> TraceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SessionTraceIds? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionId.ValueEquals(other.SessionId)
            && TraceIds.ValueEquals(other.TraceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionId);
        hash.AddValue(TraceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ExecutionSummaryClusteringResultContent
{
    /// <summary>
    /// The list of execution summary clusters identified across analyzed sessions.
    /// </summary>
    [JsonPropertyName("executionSummaries")]
    public required IReadOnlyList<ExecutionSummaryCluster> ExecutionSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExecutionSummaryClusteringResultContent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecutionSummaries.ValueEquals(other.ExecutionSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExecutionSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

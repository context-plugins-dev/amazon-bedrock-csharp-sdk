using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationJobResults
{
    /// <summary>
    /// The number of sessions that have been successfully evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfSessionsCompleted")]
    public int? NumberOfSessionsCompleted { get; init; }

    /// <summary>
    /// The number of sessions currently being evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfSessionsInProgress")]
    public int? NumberOfSessionsInProgress { get; init; }

    /// <summary>
    /// The number of sessions that failed evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfSessionsFailed")]
    public int? NumberOfSessionsFailed { get; init; }

    /// <summary>
    /// The total number of sessions included in the batch evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalNumberOfSessions")]
    public int? TotalNumberOfSessions { get; init; }

    /// <summary>
    /// The number of sessions that were ignored during evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfSessionsIgnored")]
    public int? NumberOfSessionsIgnored { get; init; }

    /// <summary>
    /// A list of per-evaluator summary statistics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluatorSummaries")]
    public IReadOnlyList<EvaluatorSummary>? EvaluatorSummaries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationJobResults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NumberOfSessionsCompleted.ValueEquals(other.NumberOfSessionsCompleted)
            && NumberOfSessionsInProgress.ValueEquals(other.NumberOfSessionsInProgress)
            && NumberOfSessionsFailed.ValueEquals(other.NumberOfSessionsFailed)
            && TotalNumberOfSessions.ValueEquals(other.TotalNumberOfSessions)
            && NumberOfSessionsIgnored.ValueEquals(other.NumberOfSessionsIgnored)
            && EvaluatorSummaries.ValueEquals(other.EvaluatorSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NumberOfSessionsCompleted);
        hash.AddValue(NumberOfSessionsInProgress);
        hash.AddValue(NumberOfSessionsFailed);
        hash.AddValue(TotalNumberOfSessions);
        hash.AddValue(NumberOfSessionsIgnored);
        hash.AddValue(EvaluatorSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

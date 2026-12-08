using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BatchDeleteEvaluationJobResponse
{
    /// <summary>
    /// A JSON object containing the HTTP status codes and the ARNs of evaluation jobs that failed to be deleted.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<BatchDeleteEvaluationJobError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of evaluation jobs for deletion.
    /// </summary>
    [JsonPropertyName("evaluationJobs")]
    public required IReadOnlyList<BatchDeleteEvaluationJobItem> EvaluationJobs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDeleteEvaluationJobResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Errors.ValueEquals(other.Errors)
            && EvaluationJobs.ValueEquals(other.EvaluationJobs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Errors);
        hash.AddValue(EvaluationJobs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

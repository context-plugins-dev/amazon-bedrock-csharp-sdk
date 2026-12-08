using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BatchDeleteAdvancedPromptOptimizationJobResponse
{
    /// <summary>
    /// A list of errors encountered during batch deletion.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<BatchDeleteAdvancedPromptOptimizationJobError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of successfully deleted advanced prompt optimization jobs.
    /// </summary>
    [JsonPropertyName("advancedPromptOptimizationJobs")]
    public required IReadOnlyList<BatchDeleteAdvancedPromptOptimizationJobItem> AdvancedPromptOptimizationJobs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDeleteAdvancedPromptOptimizationJobResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Errors.ValueEquals(other.Errors)
            && AdvancedPromptOptimizationJobs.ValueEquals(other.AdvancedPromptOptimizationJobs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Errors);
        hash.AddValue(AdvancedPromptOptimizationJobs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

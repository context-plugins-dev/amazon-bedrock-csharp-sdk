using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BatchDeleteAdvancedPromptOptimizationJobItem
{
    /// <summary>
    /// The identifier of the deleted job.
    /// </summary>
    [JsonPropertyName("jobIdentifier")]
    public required string JobIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the deleted job.
    /// </summary>
    [JsonPropertyName("jobStatus")]
    public required JobStatusBatchDeleteAdvancedPromptOptimizationJobItem JobStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

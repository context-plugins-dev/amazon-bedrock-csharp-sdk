using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BatchDeleteEvaluationJobItem
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the evaluation job for deletion.
    /// </summary>
    [JsonPropertyName("jobIdentifier")]
    public required string JobIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the evaluation job for deletion.
    /// </summary>
    [JsonPropertyName("jobStatus")]
    public required JobStatusAmazonBedrockEvaluationJobsApi JobStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record StopBatchEvaluationResponse
{
    /// <summary>
    /// The unique identifier of the stopped batch evaluation.
    /// </summary>
    [JsonPropertyName("batchEvaluationId")]
    public required string BatchEvaluationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the stopped batch evaluation.
    /// </summary>
    [JsonPropertyName("batchEvaluationArn")]
    public required string BatchEvaluationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the batch evaluation after the stop request.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusStopBatchEvaluationResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the batch evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateEvaluatorResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the created evaluator.
    /// </summary>
    [JsonPropertyName("evaluatorArn")]
    public required string EvaluatorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the created evaluator.
    /// </summary>
    [JsonPropertyName("evaluatorId")]
    public required string EvaluatorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the evaluator was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the evaluator creation operation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusCreateEvaluatorResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

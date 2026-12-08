using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateOnlineEvaluationConfigResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the created online evaluation configuration.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigArn")]
    public required string OnlineEvaluationConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the created online evaluation configuration.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigId")]
    public required string OnlineEvaluationConfigId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the online evaluation configuration was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputConfig")]
    public BedrockAgentcoreControlOutputConfig? OutputConfig { get; init; }

    /// <summary>
    /// The status of the online evaluation configuration.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockOnlineEvaluationConfigsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The execution status indicating whether the online evaluation is currently running.
    /// </summary>
    [JsonPropertyName("executionStatus")]
    public required ExecutionStatusAmazonBedrockOnlineEvaluationConfigsApi ExecutionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for failure if the online evaluation configuration creation or execution failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

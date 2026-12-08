using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record FlowExecutionSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the flow execution.
    /// </summary>
    [JsonPropertyName("executionArn")]
    public required string ExecutionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the flow alias used for the execution.
    /// </summary>
    [JsonPropertyName("flowAliasIdentifier")]
    public required string FlowAliasIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    [JsonPropertyName("flowIdentifier")]
    public required string FlowIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the flow used for the execution.
    /// </summary>
    [JsonPropertyName("flowVersion")]
    public required string FlowVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the flow execution. Flow executions time out after 24 hours.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockExecutionsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the flow execution was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the flow execution ended. This field is only populated when the execution has completed, failed, timed out, or been aborted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endedAt")]
    public DateTimeOffset? EndedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

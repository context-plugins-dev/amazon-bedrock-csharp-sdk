using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record StopFlowExecutionResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the flow execution that was stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionArn")]
    public string? ExecutionArn { get; init; }

    /// <summary>
    /// The updated status of the flow execution after the stop request. This will typically be ABORTED if the execution was successfully stopped.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusStopFlowExecutionResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

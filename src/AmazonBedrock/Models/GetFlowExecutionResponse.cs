using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetFlowExecutionResponse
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
    /// The current status of the flow execution. Flow executions time out after 24 hours.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockExecutionsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the flow execution started.
    /// </summary>
    [JsonPropertyName("startedAt")]
    public required DateTimeOffset StartedAt { get; init; }

    /// <summary>
    /// The timestamp when the flow execution ended. This field is only populated when the execution has completed, failed, timed out, or been aborted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endedAt")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// A list of errors that occurred during the flow execution. Each error includes an error code, message, and the node where the error occurred, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<FlowExecutionError>? Errors { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetFlowExecutionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecutionArn.ValueEquals(other.ExecutionArn)
            && Status.ValueEquals(other.Status)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && Errors.ValueEquals(other.Errors)
            && FlowAliasIdentifier.ValueEquals(other.FlowAliasIdentifier)
            && FlowIdentifier.ValueEquals(other.FlowIdentifier)
            && FlowVersion.ValueEquals(other.FlowVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExecutionArn);
        hash.AddValue(Status);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(Errors);
        hash.AddValue(FlowAliasIdentifier);
        hash.AddValue(FlowIdentifier);
        hash.AddValue(FlowVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

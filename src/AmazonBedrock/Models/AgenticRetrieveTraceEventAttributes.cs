using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgenticRetrieveTraceEventAttributes
{
    /// <summary>
    /// The current step in the retrieval process.
    /// </summary>
    [JsonPropertyName("step")]
    public required Step Step
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the current step.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAgenticRetrieveTraceEventAttributes Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A human-readable message describing the trace event.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of actions taken during this step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<AgenticRetrieveAction>? Actions { get; init; }

    /// <summary>
    /// Warnings generated during this step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warnings")]
    public IReadOnlyList<AgenticRetrieveWarning>? Warnings { get; init; }

    /// <summary>
    /// Failures that occurred during this step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failures")]
    public IReadOnlyList<AgenticRetrieveFailure>? Failures { get; init; }

    /// <summary>
    /// Metadata about the retrieval sources used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrievalMetadata")]
    public IReadOnlyList<AgenticRetrieveSourceMetadata>? RetrievalMetadata { get; init; }

    /// <summary>
    /// The retrieval results from this step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrievalResponse")]
    public IReadOnlyList<AgenticRetrieveTraceResultItem>? RetrievalResponse { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appliedInstruction")]
    public AgenticRetrieveAppliedInstruction? AppliedInstruction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgenticRetrieveTraceEventAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Step.ValueEquals(other.Step)
            && Status.ValueEquals(other.Status)
            && Message.ValueEquals(other.Message)
            && Actions.ValueEquals(other.Actions)
            && Warnings.ValueEquals(other.Warnings)
            && Failures.ValueEquals(other.Failures)
            && RetrievalMetadata.ValueEquals(other.RetrievalMetadata)
            && RetrievalResponse.ValueEquals(other.RetrievalResponse)
            && AppliedInstruction.ValueEquals(other.AppliedInstruction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Step);
        hash.AddValue(Status);
        hash.AddValue(Message);
        hash.AddValue(Actions);
        hash.AddValue(Warnings);
        hash.AddValue(Failures);
        hash.AddValue(RetrievalMetadata);
        hash.AddValue(RetrievalResponse);
        hash.AddValue(AppliedInstruction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

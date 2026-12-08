using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetAbTestResponse
{
    /// <summary>
    /// The unique identifier of the A/B test.
    /// </summary>
    [JsonPropertyName("abTestId")]
    public required string AbTestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the A/B test.
    /// </summary>
    [JsonPropertyName("abTestArn")]
    public required string AbTestArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the A/B test.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the A/B test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The current status of the A/B test.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The execution status indicating whether the A/B test is currently running.
    /// </summary>
    [JsonPropertyName("executionStatus")]
    public required ExecutionStatusVariantGhrmej ExecutionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway used for traffic splitting.
    /// </summary>
    [JsonPropertyName("gatewayArn")]
    public required string GatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of variants in the A/B test.
    /// </summary>
    [JsonPropertyName("variants")]
    public required IReadOnlyList<Variant> Variants
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gatewayFilter")]
    public GatewayFilter? GatewayFilter { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("evaluationConfig")]
    public required AbTestEvaluationConfig EvaluationConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM role ARN used by the A/B test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The identifier of the current run of the A/B test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentRunId")]
    public string? CurrentRunId { get; init; }

    /// <summary>
    /// The error details if the A/B test encountered failures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorDetails")]
    public IReadOnlyList<string>? ErrorDetails { get; init; }

    /// <summary>
    /// The timestamp when the A/B test was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public string? StartedAt { get; init; }

    /// <summary>
    /// The timestamp when the A/B test was stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stoppedAt")]
    public string? StoppedAt { get; init; }

    /// <summary>
    /// The timestamp when the A/B test will automatically expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxDurationExpiresAt")]
    public string? MaxDurationExpiresAt { get; init; }

    /// <summary>
    /// The timestamp when the A/B test was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the A/B test was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public AbTestResults? Results { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetAbTestResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AbTestId.ValueEquals(other.AbTestId)
            && AbTestArn.ValueEquals(other.AbTestArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && ExecutionStatus.ValueEquals(other.ExecutionStatus)
            && GatewayArn.ValueEquals(other.GatewayArn)
            && Variants.ValueEquals(other.Variants)
            && GatewayFilter.ValueEquals(other.GatewayFilter)
            && EvaluationConfig.ValueEquals(other.EvaluationConfig)
            && RoleArn.ValueEquals(other.RoleArn)
            && CurrentRunId.ValueEquals(other.CurrentRunId)
            && ErrorDetails.ValueEquals(other.ErrorDetails)
            && StartedAt.ValueEquals(other.StartedAt)
            && StoppedAt.ValueEquals(other.StoppedAt)
            && MaxDurationExpiresAt.ValueEquals(other.MaxDurationExpiresAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Results.ValueEquals(other.Results)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AbTestId);
        hash.AddValue(AbTestArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(ExecutionStatus);
        hash.AddValue(GatewayArn);
        hash.AddValue(Variants);
        hash.AddValue(GatewayFilter);
        hash.AddValue(EvaluationConfig);
        hash.AddValue(RoleArn);
        hash.AddValue(CurrentRunId);
        hash.AddValue(ErrorDetails);
        hash.AddValue(StartedAt);
        hash.AddValue(StoppedAt);
        hash.AddValue(MaxDurationExpiresAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Results);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

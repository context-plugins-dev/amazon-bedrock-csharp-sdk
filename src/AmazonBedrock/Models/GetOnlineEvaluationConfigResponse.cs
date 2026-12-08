using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetOnlineEvaluationConfigResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the online evaluation configuration.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigArn")]
    public required string OnlineEvaluationConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the online evaluation configuration.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigId")]
    public required string OnlineEvaluationConfigId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the online evaluation configuration.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigName")]
    public required string OnlineEvaluationConfigName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the online evaluation configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("rule")]
    public required Rule Rule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("dataSourceConfig")]
    public required BedrockAgentcoreControlDataSourceConfig DataSourceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of evaluators applied during online evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluators")]
    public IReadOnlyList<EvaluatorReference>? Evaluators { get; init; }

    /// <summary>
    /// The list of insight types configured for this evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("insights")]
    public IReadOnlyList<Insight>? Insights { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusteringConfig")]
    public ClusteringConfig? ClusteringConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputConfig")]
    public BedrockAgentcoreControlOutputConfig? OutputConfig { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role used for evaluation execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationExecutionRoleArn")]
    public string? EvaluationExecutionRoleArn { get; init; }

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
    /// The timestamp when the online evaluation configuration was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the online evaluation configuration was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for failure if the online evaluation configuration execution failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetOnlineEvaluationConfigResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OnlineEvaluationConfigArn.ValueEquals(other.OnlineEvaluationConfigArn)
            && OnlineEvaluationConfigId.ValueEquals(other.OnlineEvaluationConfigId)
            && OnlineEvaluationConfigName.ValueEquals(other.OnlineEvaluationConfigName)
            && Description.ValueEquals(other.Description)
            && Rule.ValueEquals(other.Rule)
            && DataSourceConfig.ValueEquals(other.DataSourceConfig)
            && Evaluators.ValueEquals(other.Evaluators)
            && Insights.ValueEquals(other.Insights)
            && ClusteringConfig.ValueEquals(other.ClusteringConfig)
            && OutputConfig.ValueEquals(other.OutputConfig)
            && EvaluationExecutionRoleArn.ValueEquals(other.EvaluationExecutionRoleArn)
            && Status.ValueEquals(other.Status)
            && ExecutionStatus.ValueEquals(other.ExecutionStatus)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && FailureReason.ValueEquals(other.FailureReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OnlineEvaluationConfigArn);
        hash.AddValue(OnlineEvaluationConfigId);
        hash.AddValue(OnlineEvaluationConfigName);
        hash.AddValue(Description);
        hash.AddValue(Rule);
        hash.AddValue(DataSourceConfig);
        hash.AddValue(Evaluators);
        hash.AddValue(Insights);
        hash.AddValue(ClusteringConfig);
        hash.AddValue(OutputConfig);
        hash.AddValue(EvaluationExecutionRoleArn);
        hash.AddValue(Status);
        hash.AddValue(ExecutionStatus);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(FailureReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

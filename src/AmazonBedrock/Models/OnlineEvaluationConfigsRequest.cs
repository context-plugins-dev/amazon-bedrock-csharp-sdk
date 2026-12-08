using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record OnlineEvaluationConfigsRequest
{
    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If you don't specify this field, a value is randomly generated for you. If this token matches a previous request, the service ignores the request, but doesn't return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The updated description of the online evaluation configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rule")]
    public Rule? Rule { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSourceConfig")]
    public BedrockAgentcoreControlDataSourceConfig? DataSourceConfig { get; init; }

    /// <summary>
    /// The updated list of evaluators to apply during online evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluators")]
    public IReadOnlyList<EvaluatorReference>? Evaluators { get; init; }

    /// <summary>
    /// The updated list of insight types to run against agent sessions.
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
    /// The updated Amazon Resource Name (ARN) of the IAM role used for evaluation execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationExecutionRoleArn")]
    public string? EvaluationExecutionRoleArn { get; init; }

    /// <summary>
    /// The updated execution status to enable or disable the online evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionStatus")]
    public ExecutionStatusOnlineEvaluationConfigsRequest? ExecutionStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OnlineEvaluationConfigsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Description.ValueEquals(other.Description)
            && Rule.ValueEquals(other.Rule)
            && DataSourceConfig.ValueEquals(other.DataSourceConfig)
            && Evaluators.ValueEquals(other.Evaluators)
            && Insights.ValueEquals(other.Insights)
            && ClusteringConfig.ValueEquals(other.ClusteringConfig)
            && OutputConfig.ValueEquals(other.OutputConfig)
            && EvaluationExecutionRoleArn.ValueEquals(other.EvaluationExecutionRoleArn)
            && ExecutionStatus.ValueEquals(other.ExecutionStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Description);
        hash.AddValue(Rule);
        hash.AddValue(DataSourceConfig);
        hash.AddValue(Evaluators);
        hash.AddValue(Insights);
        hash.AddValue(ClusteringConfig);
        hash.AddValue(OutputConfig);
        hash.AddValue(EvaluationExecutionRoleArn);
        hash.AddValue(ExecutionStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

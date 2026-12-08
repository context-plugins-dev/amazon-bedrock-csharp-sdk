using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OnlineEvaluationConfigsCreateRequest
{
    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If you don't specify this field, a value is randomly generated for you. If this token matches a previous request, the service ignores the request, but doesn't return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The name of the online evaluation configuration. Must be unique within your account.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigName")]
    public required string OnlineEvaluationConfigName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the online evaluation configuration that explains its monitoring purpose and scope.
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
    /// The list of evaluators to apply during online evaluation. Can include both built-in evaluators and custom evaluators created with CreateEvaluator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluators")]
    public IReadOnlyList<EvaluatorReference>? Evaluators { get; init; }

    /// <summary>
    /// The list of insight types to run against agent sessions.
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
    /// The Amazon Resource Name (ARN) of the IAM role that grants permissions to read from CloudWatch logs, write evaluation results, and invoke Amazon Bedrock models for evaluation. If the configuration references evaluators encrypted with a customer managed KMS key, this role must also have kms:Decrypt permission on the KMS key. The service validates this permission at configuration creation time. For more information, see Encryption at rest for AgentCore Evaluations.
    /// </summary>
    [JsonPropertyName("evaluationExecutionRoleArn")]
    public required string EvaluationExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether to enable the online evaluation configuration immediately upon creation. If true, evaluation begins automatically.
    /// </summary>
    [JsonPropertyName("enableOnCreate")]
    public required bool EnableOnCreate { get; init; }

    /// <summary>
    /// A map of tag keys and values to assign to an AgentCore Online Evaluation Config. Tags enable you to categorize your resources in different ways, for example, by purpose, owner, or environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OnlineEvaluationConfigsCreateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && OnlineEvaluationConfigName.ValueEquals(other.OnlineEvaluationConfigName)
            && Description.ValueEquals(other.Description)
            && Rule.ValueEquals(other.Rule)
            && DataSourceConfig.ValueEquals(other.DataSourceConfig)
            && Evaluators.ValueEquals(other.Evaluators)
            && Insights.ValueEquals(other.Insights)
            && ClusteringConfig.ValueEquals(other.ClusteringConfig)
            && OutputConfig.ValueEquals(other.OutputConfig)
            && EvaluationExecutionRoleArn.ValueEquals(other.EvaluationExecutionRoleArn)
            && EnableOnCreate.ValueEquals(other.EnableOnCreate)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(OnlineEvaluationConfigName);
        hash.AddValue(Description);
        hash.AddValue(Rule);
        hash.AddValue(DataSourceConfig);
        hash.AddValue(Evaluators);
        hash.AddValue(Insights);
        hash.AddValue(ClusteringConfig);
        hash.AddValue(OutputConfig);
        hash.AddValue(EvaluationExecutionRoleArn);
        hash.AddValue(EnableOnCreate);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

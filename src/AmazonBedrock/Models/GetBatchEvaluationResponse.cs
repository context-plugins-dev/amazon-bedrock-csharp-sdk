using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetBatchEvaluationResponse
{
    /// <summary>
    /// The unique identifier of the batch evaluation.
    /// </summary>
    [JsonPropertyName("batchEvaluationId")]
    public required string BatchEvaluationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the batch evaluation.
    /// </summary>
    [JsonPropertyName("batchEvaluationArn")]
    public required string BatchEvaluationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the batch evaluation.
    /// </summary>
    [JsonPropertyName("batchEvaluationName")]
    public required string BatchEvaluationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the batch evaluation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockEvaluationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the batch evaluation was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of evaluators applied during the batch evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluators")]
    public IReadOnlyList<Evaluator>? Evaluators { get; init; }

    /// <summary>
    /// The list of insight analyses applied during the batch evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("insights")]
    public IReadOnlyList<Insight>? Insights { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSourceConfig")]
    public DataSourceConfig? DataSourceConfig { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputConfig")]
    public BedrockAgentcoreOutputConfig? OutputConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationResults")]
    public EvaluationJobResults? EvaluationResults { get; init; }

    /// <summary>
    /// The insights generated when the batch evaluation includes the Builtin.FailureAnalysis evaluator. Each insight groups related failures found across the evaluated sessions. An empty list means that no failures were found. If the analysis fails, this field is omitted and errorDetails describes the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("insightResults")]
    public IReadOnlyList<InsightResult>? InsightResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureAnalysisResult")]
    public FailureAnalysisResultContent? FailureAnalysisResult { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userIntentResult")]
    public UserIntentClusteringResultContent? UserIntentResult { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionSummaryResult")]
    public ExecutionSummaryClusteringResultContent? ExecutionSummaryResult { get; init; }

    /// <summary>
    /// The error details if the batch evaluation encountered failures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorDetails")]
    public IReadOnlyList<string>? ErrorDetails { get; init; }

    /// <summary>
    /// The description of the batch evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp when the batch evaluation was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// The ARN of the KMS key used to encrypt evaluation data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetBatchEvaluationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BatchEvaluationId.ValueEquals(other.BatchEvaluationId)
            && BatchEvaluationArn.ValueEquals(other.BatchEvaluationArn)
            && BatchEvaluationName.ValueEquals(other.BatchEvaluationName)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Evaluators.ValueEquals(other.Evaluators)
            && Insights.ValueEquals(other.Insights)
            && DataSourceConfig.ValueEquals(other.DataSourceConfig)
            && OutputConfig.ValueEquals(other.OutputConfig)
            && EvaluationResults.ValueEquals(other.EvaluationResults)
            && InsightResults.ValueEquals(other.InsightResults)
            && FailureAnalysisResult.ValueEquals(other.FailureAnalysisResult)
            && UserIntentResult.ValueEquals(other.UserIntentResult)
            && ExecutionSummaryResult.ValueEquals(other.ExecutionSummaryResult)
            && ErrorDetails.ValueEquals(other.ErrorDetails)
            && Description.ValueEquals(other.Description)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BatchEvaluationId);
        hash.AddValue(BatchEvaluationArn);
        hash.AddValue(BatchEvaluationName);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(Evaluators);
        hash.AddValue(Insights);
        hash.AddValue(DataSourceConfig);
        hash.AddValue(OutputConfig);
        hash.AddValue(EvaluationResults);
        hash.AddValue(InsightResults);
        hash.AddValue(FailureAnalysisResult);
        hash.AddValue(UserIntentResult);
        hash.AddValue(ExecutionSummaryResult);
        hash.AddValue(ErrorDetails);
        hash.AddValue(Description);
        hash.AddValue(UpdatedAt);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

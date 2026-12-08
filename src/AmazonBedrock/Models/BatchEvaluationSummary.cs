using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BatchEvaluationSummary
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
    /// The description of the batch evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationResults")]
    public EvaluationJobResults? EvaluationResults { get; init; }

    /// <summary>
    /// The error details if the batch evaluation encountered failures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorDetails")]
    public IReadOnlyList<string>? ErrorDetails { get; init; }

    /// <summary>
    /// The ARN of the KMS key used to encrypt evaluation data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// The timestamp when the batch evaluation was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchEvaluationSummary? other)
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
            && Description.ValueEquals(other.Description)
            && Evaluators.ValueEquals(other.Evaluators)
            && Insights.ValueEquals(other.Insights)
            && EvaluationResults.ValueEquals(other.EvaluationResults)
            && ErrorDetails.ValueEquals(other.ErrorDetails)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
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
        hash.AddValue(Description);
        hash.AddValue(Evaluators);
        hash.AddValue(Insights);
        hash.AddValue(EvaluationResults);
        hash.AddValue(ErrorDetails);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

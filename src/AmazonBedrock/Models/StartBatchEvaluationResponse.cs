using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record StartBatchEvaluationResponse
{
    /// <summary>
    /// The unique identifier of the created batch evaluation.
    /// </summary>
    [JsonPropertyName("batchEvaluationId")]
    public required string BatchEvaluationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the created batch evaluation.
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
    /// The status of the batch evaluation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusStartBatchEvaluationResponse Status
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
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputConfig")]
    public BedrockAgentcoreOutputConfig? OutputConfig { get; init; }

    /// <summary>
    /// The tags associated with the batch evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The ARN of the KMS key used to encrypt evaluation data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// The description of the batch evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartBatchEvaluationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BatchEvaluationId.ValueEquals(other.BatchEvaluationId)
            && BatchEvaluationArn.ValueEquals(other.BatchEvaluationArn)
            && BatchEvaluationName.ValueEquals(other.BatchEvaluationName)
            && Evaluators.ValueEquals(other.Evaluators)
            && Insights.ValueEquals(other.Insights)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && OutputConfig.ValueEquals(other.OutputConfig)
            && Tags.ValueEquals(other.Tags)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BatchEvaluationId);
        hash.AddValue(BatchEvaluationArn);
        hash.AddValue(BatchEvaluationName);
        hash.AddValue(Evaluators);
        hash.AddValue(Insights);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(OutputConfig);
        hash.AddValue(Tags);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationsBatchEvaluateRequest
{
    /// <summary>
    /// The name of the batch evaluation. Must be unique within your account.
    /// </summary>
    [JsonPropertyName("batchEvaluationName")]
    public required string BatchEvaluationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of evaluators to apply during the batch evaluation. Can include both built-in evaluators and custom evaluators. Maximum of 10 evaluators.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluators")]
    public IReadOnlyList<Evaluator>? Evaluators { get; init; }

    /// <summary>
    /// The list of insight analyses to run against sessions during the batch evaluation. Maximum of 10 insights.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("insights")]
    public IReadOnlyList<Insight>? Insights { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("dataSourceConfig")]
    public required DataSourceConfig DataSourceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, the service ignores the request, but does not return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationMetadata")]
    public EvaluationMetadata? EvaluationMetadata { get; init; }

    /// <summary>
    /// A map of tag keys and values to associate with the batch evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The ARN of the KMS key used to encrypt evaluation data. If provided, customer data is encrypted at rest with the specified key.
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

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputConfig")]
    public BedrockAgentcoreOutputConfig? OutputConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationsBatchEvaluateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BatchEvaluationName.ValueEquals(other.BatchEvaluationName)
            && Evaluators.ValueEquals(other.Evaluators)
            && Insights.ValueEquals(other.Insights)
            && DataSourceConfig.ValueEquals(other.DataSourceConfig)
            && ClientToken.ValueEquals(other.ClientToken)
            && EvaluationMetadata.ValueEquals(other.EvaluationMetadata)
            && Tags.ValueEquals(other.Tags)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && Description.ValueEquals(other.Description)
            && OutputConfig.ValueEquals(other.OutputConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BatchEvaluationName);
        hash.AddValue(Evaluators);
        hash.AddValue(Insights);
        hash.AddValue(DataSourceConfig);
        hash.AddValue(ClientToken);
        hash.AddValue(EvaluationMetadata);
        hash.AddValue(Tags);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(Description);
        hash.AddValue(OutputConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

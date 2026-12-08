using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record EvaluationSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the evaluation job.
    /// </summary>
    [JsonPropertyName("jobArn")]
    public required string JobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name for the evaluation job.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the evaluation job.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockEvaluationJobsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the evaluation job was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// Specifies whether the evaluation job is automated or human-based.
    /// </summary>
    [JsonPropertyName("jobType")]
    public required JobType JobType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of task for model evaluation.
    /// </summary>
    [JsonPropertyName("evaluationTaskTypes")]
    public required IReadOnlyList<EvaluationTaskType> EvaluationTaskTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the model(s) used for the evaluation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelIdentifiers")]
    public IReadOnlyList<string>? ModelIdentifiers { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the knowledge base resources used for a knowledge base evaluation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ragIdentifiers")]
    public IReadOnlyList<string>? RagIdentifiers { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the models used to compute the metrics for a knowledge base evaluation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluatorModelIdentifiers")]
    public IReadOnlyList<string>? EvaluatorModelIdentifiers { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the models used to compute custom metrics in an Amazon Bedrock evaluation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customMetricsEvaluatorModelIdentifiers")]
    public IReadOnlyList<string>? CustomMetricsEvaluatorModelIdentifiers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceConfigSummary")]
    public EvaluationInferenceConfigSummary? InferenceConfigSummary { get; init; }

    /// <summary>
    /// Specifies whether the evaluation job is for evaluating a model or evaluating a knowledge base (retrieval and response generation).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationType")]
    public ApplicationType? ApplicationType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobArn.ValueEquals(other.JobArn)
            && JobName.ValueEquals(other.JobName)
            && Status.ValueEquals(other.Status)
            && CreationTime.ValueEquals(other.CreationTime)
            && JobType.ValueEquals(other.JobType)
            && EvaluationTaskTypes.ValueEquals(other.EvaluationTaskTypes)
            && ModelIdentifiers.ValueEquals(other.ModelIdentifiers)
            && RagIdentifiers.ValueEquals(other.RagIdentifiers)
            && EvaluatorModelIdentifiers.ValueEquals(other.EvaluatorModelIdentifiers)
            && CustomMetricsEvaluatorModelIdentifiers.ValueEquals(other.CustomMetricsEvaluatorModelIdentifiers)
            && InferenceConfigSummary.ValueEquals(other.InferenceConfigSummary)
            && ApplicationType.ValueEquals(other.ApplicationType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobArn);
        hash.AddValue(JobName);
        hash.AddValue(Status);
        hash.AddValue(CreationTime);
        hash.AddValue(JobType);
        hash.AddValue(EvaluationTaskTypes);
        hash.AddValue(ModelIdentifiers);
        hash.AddValue(RagIdentifiers);
        hash.AddValue(EvaluatorModelIdentifiers);
        hash.AddValue(CustomMetricsEvaluatorModelIdentifiers);
        hash.AddValue(InferenceConfigSummary);
        hash.AddValue(ApplicationType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

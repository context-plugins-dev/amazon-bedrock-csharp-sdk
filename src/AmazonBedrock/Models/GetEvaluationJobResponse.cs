using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetEvaluationJobResponse
{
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
    /// The Amazon Resource Name (ARN) of the evaluation job.
    /// </summary>
    [JsonPropertyName("jobArn")]
    public required string JobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the evaluation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDescription")]
    public string? JobDescription { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM service role used in the evaluation job.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the customer managed encryption key specified when the evaluation job was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerEncryptionKeyId")]
    public string? CustomerEncryptionKeyId { get; init; }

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
    /// Specifies whether the evaluation job is for evaluating a model or evaluating a knowledge base (retrieval and response generation).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationType")]
    public ApplicationType? ApplicationType { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("evaluationConfig")]
    public required EvaluationConfig EvaluationConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("inferenceConfig")]
    public required EvaluationInferenceConfig InferenceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputDataConfig")]
    public required EvaluationOutputDataConfig OutputDataConfig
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
    /// The time the evaluation job was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// A list of strings that specify why the evaluation job failed to create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureMessages")]
    public IReadOnlyList<string>? FailureMessages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEvaluationJobResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobName.ValueEquals(other.JobName)
            && Status.ValueEquals(other.Status)
            && JobArn.ValueEquals(other.JobArn)
            && JobDescription.ValueEquals(other.JobDescription)
            && RoleArn.ValueEquals(other.RoleArn)
            && CustomerEncryptionKeyId.ValueEquals(other.CustomerEncryptionKeyId)
            && JobType.ValueEquals(other.JobType)
            && ApplicationType.ValueEquals(other.ApplicationType)
            && EvaluationConfig.ValueEquals(other.EvaluationConfig)
            && InferenceConfig.ValueEquals(other.InferenceConfig)
            && OutputDataConfig.ValueEquals(other.OutputDataConfig)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && FailureMessages.ValueEquals(other.FailureMessages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobName);
        hash.AddValue(Status);
        hash.AddValue(JobArn);
        hash.AddValue(JobDescription);
        hash.AddValue(RoleArn);
        hash.AddValue(CustomerEncryptionKeyId);
        hash.AddValue(JobType);
        hash.AddValue(ApplicationType);
        hash.AddValue(EvaluationConfig);
        hash.AddValue(InferenceConfig);
        hash.AddValue(OutputDataConfig);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(FailureMessages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

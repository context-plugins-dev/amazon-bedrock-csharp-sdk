using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record EvaluationJobsRequest
{
    /// <summary>
    /// A name for the evaluation job. Names must unique with your Amazon Web Services account, and your account's Amazon Web Services region.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the evaluation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDescription")]
    public string? JobDescription { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request, but does not return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM service role that Amazon Bedrock can assume to perform tasks on your behalf. To learn more about the required permissions, see Required permissions for model evaluations.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify your customer managed encryption key Amazon Resource Name (ARN) that will be used to encrypt your evaluation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerEncryptionKeyId")]
    public string? CustomerEncryptionKeyId { get; init; }

    /// <summary>
    /// Tags to attach to the model evaluation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTags")]
    public IReadOnlyList<Tag>? JobTags { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationJobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobName.ValueEquals(other.JobName)
            && JobDescription.ValueEquals(other.JobDescription)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && RoleArn.ValueEquals(other.RoleArn)
            && CustomerEncryptionKeyId.ValueEquals(other.CustomerEncryptionKeyId)
            && JobTags.ValueEquals(other.JobTags)
            && ApplicationType.ValueEquals(other.ApplicationType)
            && EvaluationConfig.ValueEquals(other.EvaluationConfig)
            && InferenceConfig.ValueEquals(other.InferenceConfig)
            && OutputDataConfig.ValueEquals(other.OutputDataConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobName);
        hash.AddValue(JobDescription);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(RoleArn);
        hash.AddValue(CustomerEncryptionKeyId);
        hash.AddValue(JobTags);
        hash.AddValue(ApplicationType);
        hash.AddValue(EvaluationConfig);
        hash.AddValue(InferenceConfig);
        hash.AddValue(OutputDataConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

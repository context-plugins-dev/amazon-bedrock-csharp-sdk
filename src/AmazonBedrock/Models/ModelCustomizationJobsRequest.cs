using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ModelCustomizationJobsRequest
{
    /// <summary>
    /// A name for the fine-tuning job.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A name for the resulting custom model.
    /// </summary>
    [JsonPropertyName("customModelName")]
    public required string CustomModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM service role that Amazon Bedrock can assume to perform tasks on your behalf. For example, during model training, Amazon Bedrock needs your permission to read input data from an S3 bucket, write model artifacts to an S3 bucket. To pass this role to Amazon Bedrock, the caller of this API must have the iam:PassRole permission.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request, but does not return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// Name of the base model.
    /// </summary>
    [JsonPropertyName("baseModelIdentifier")]
    public required string BaseModelIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The customization type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customizationType")]
    public CustomizationTypeModelCustomizationJobsRequest? CustomizationType { get; init; }

    /// <summary>
    /// The custom model is encrypted at rest using this key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customModelKmsKeyId")]
    public string? CustomModelKmsKeyId { get; init; }

    /// <summary>
    /// Tags to attach to the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTags")]
    public IReadOnlyList<Tag>? JobTags { get; init; }

    /// <summary>
    /// Tags to attach to the resulting custom model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customModelTags")]
    public IReadOnlyList<Tag>? CustomModelTags { get; init; }

    [JsonPropertyName("trainingDataConfig")]
    public required TrainingDataConfig TrainingDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationDataConfig")]
    public ValidationDataConfig? ValidationDataConfig { get; init; }

    [JsonPropertyName("outputDataConfig")]
    public required OutputDataConfig OutputDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Parameters related to tuning the model. For details on the format for different models, see Custom model hyperparameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hyperParameters")]
    public IReadOnlyDictionary<string, string>? HyperParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConfig")]
    public VpcConfig? VpcConfig { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customizationConfig")]
    public CustomizationConfig? CustomizationConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModelCustomizationJobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobName.ValueEquals(other.JobName)
            && CustomModelName.ValueEquals(other.CustomModelName)
            && RoleArn.ValueEquals(other.RoleArn)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && BaseModelIdentifier.ValueEquals(other.BaseModelIdentifier)
            && CustomizationType.ValueEquals(other.CustomizationType)
            && CustomModelKmsKeyId.ValueEquals(other.CustomModelKmsKeyId)
            && JobTags.ValueEquals(other.JobTags)
            && CustomModelTags.ValueEquals(other.CustomModelTags)
            && TrainingDataConfig.ValueEquals(other.TrainingDataConfig)
            && ValidationDataConfig.ValueEquals(other.ValidationDataConfig)
            && OutputDataConfig.ValueEquals(other.OutputDataConfig)
            && HyperParameters.ValueEquals(other.HyperParameters)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && CustomizationConfig.ValueEquals(other.CustomizationConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobName);
        hash.AddValue(CustomModelName);
        hash.AddValue(RoleArn);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(BaseModelIdentifier);
        hash.AddValue(CustomizationType);
        hash.AddValue(CustomModelKmsKeyId);
        hash.AddValue(JobTags);
        hash.AddValue(CustomModelTags);
        hash.AddValue(TrainingDataConfig);
        hash.AddValue(ValidationDataConfig);
        hash.AddValue(OutputDataConfig);
        hash.AddValue(HyperParameters);
        hash.AddValue(VpcConfig);
        hash.AddValue(CustomizationConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

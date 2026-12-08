using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetModelCustomizationJobResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the customization job.
    /// </summary>
    [JsonPropertyName("jobArn")]
    public required string JobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the customization job.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the output model.
    /// </summary>
    [JsonPropertyName("outputModelName")]
    public required string OutputModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the output model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputModelArn")]
    public string? OutputModelArn { get; init; }

    /// <summary>
    /// The token that you specified in the CreateCustomizationJob request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the job. A successful job transitions from in-progress to completed when the output model is ready to use. If the job failed, the failure message contains information about why the job failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGetModelCustomizationJobResponse? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusDetails")]
    public StatusDetails? StatusDetails { get; init; }

    /// <summary>
    /// Information about why the job failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureMessage")]
    public string? FailureMessage { get; init; }

    /// <summary>
    /// Time that the resource was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// Time that the resource was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// Time that the resource transitioned to terminal state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// Amazon Resource Name (ARN) of the base model.
    /// </summary>
    [JsonPropertyName("baseModelArn")]
    public required string BaseModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The hyperparameter values for the job. For details on the format for different models, see Custom model hyperparameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hyperParameters")]
    public IReadOnlyDictionary<string, string>? HyperParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("trainingDataConfig")]
    public required TrainingDataConfig TrainingDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("validationDataConfig")]
    public required ValidationDataConfig ValidationDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputDataConfig")]
    public required OutputDataConfig OutputDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of model customization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customizationType")]
    public CustomizationTypeGetCustomModelResponse? CustomizationType { get; init; }

    /// <summary>
    /// The custom model is encrypted at rest using this key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputModelKmsKeyArn")]
    public string? OutputModelKmsKeyArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trainingMetrics")]
    public TrainingMetrics? TrainingMetrics { get; init; }

    /// <summary>
    /// The loss metric for each validator that you provided in the createjob request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationMetrics")]
    public IReadOnlyList<ValidatorMetric>? ValidationMetrics { get; init; }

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

    public virtual bool Equals(GetModelCustomizationJobResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobArn.ValueEquals(other.JobArn)
            && JobName.ValueEquals(other.JobName)
            && OutputModelName.ValueEquals(other.OutputModelName)
            && OutputModelArn.ValueEquals(other.OutputModelArn)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && RoleArn.ValueEquals(other.RoleArn)
            && Status.ValueEquals(other.Status)
            && StatusDetails.ValueEquals(other.StatusDetails)
            && FailureMessage.ValueEquals(other.FailureMessage)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && EndTime.ValueEquals(other.EndTime)
            && BaseModelArn.ValueEquals(other.BaseModelArn)
            && HyperParameters.ValueEquals(other.HyperParameters)
            && TrainingDataConfig.ValueEquals(other.TrainingDataConfig)
            && ValidationDataConfig.ValueEquals(other.ValidationDataConfig)
            && OutputDataConfig.ValueEquals(other.OutputDataConfig)
            && CustomizationType.ValueEquals(other.CustomizationType)
            && OutputModelKmsKeyArn.ValueEquals(other.OutputModelKmsKeyArn)
            && TrainingMetrics.ValueEquals(other.TrainingMetrics)
            && ValidationMetrics.ValueEquals(other.ValidationMetrics)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && CustomizationConfig.ValueEquals(other.CustomizationConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobArn);
        hash.AddValue(JobName);
        hash.AddValue(OutputModelName);
        hash.AddValue(OutputModelArn);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(RoleArn);
        hash.AddValue(Status);
        hash.AddValue(StatusDetails);
        hash.AddValue(FailureMessage);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(EndTime);
        hash.AddValue(BaseModelArn);
        hash.AddValue(HyperParameters);
        hash.AddValue(TrainingDataConfig);
        hash.AddValue(ValidationDataConfig);
        hash.AddValue(OutputDataConfig);
        hash.AddValue(CustomizationType);
        hash.AddValue(OutputModelKmsKeyArn);
        hash.AddValue(TrainingMetrics);
        hash.AddValue(ValidationMetrics);
        hash.AddValue(VpcConfig);
        hash.AddValue(CustomizationConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

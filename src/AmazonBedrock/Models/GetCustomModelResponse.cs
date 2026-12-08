using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetCustomModelResponse
{
    /// <summary>
    /// Amazon Resource Name (ARN) associated with this model.
    /// </summary>
    [JsonPropertyName("modelArn")]
    public required string ModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Model name associated with this model.
    /// </summary>
    [JsonPropertyName("modelName")]
    public required string ModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Job name associated with this model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobName")]
    public string? JobName { get; init; }

    /// <summary>
    /// Job Amazon Resource Name (ARN) associated with this model. For models that you create with the CreateCustomModel API operation, this is NULL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobArn")]
    public string? JobArn { get; init; }

    /// <summary>
    /// Amazon Resource Name (ARN) of the base model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baseModelArn")]
    public string? BaseModelArn { get; init; }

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
    [JsonPropertyName("modelKmsKeyArn")]
    public string? ModelKmsKeyArn { get; init; }

    /// <summary>
    /// Hyperparameter values associated with this model. For details on the format for different models, see Custom model hyperparameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hyperParameters")]
    public IReadOnlyDictionary<string, string>? HyperParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trainingDataConfig")]
    public TrainingDataConfig? TrainingDataConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationDataConfig")]
    public ValidationDataConfig? ValidationDataConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputDataConfig")]
    public OutputDataConfig? OutputDataConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trainingMetrics")]
    public TrainingMetrics? TrainingMetrics { get; init; }

    /// <summary>
    /// The validation metrics from the job creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationMetrics")]
    public IReadOnlyList<ValidatorMetric>? ValidationMetrics { get; init; }

    /// <summary>
    /// Creation time of the model.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customizationConfig")]
    public CustomizationConfig? CustomizationConfig { get; init; }

    /// <summary>
    /// The current status of the custom model. Possible values include: Creating - The model is being created and validated. Active - The model has been successfully created and is ready for use. Failed - The model creation process failed. Check the failureMessage field for details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelStatus")]
    public ModelStatusGetCustomModelResponse? ModelStatus { get; init; }

    /// <summary>
    /// A failure message for any issues that occurred when creating the custom model. This is included for only a failed CreateCustomModel operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureMessage")]
    public string? FailureMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCustomModelResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelArn.ValueEquals(other.ModelArn)
            && ModelName.ValueEquals(other.ModelName)
            && JobName.ValueEquals(other.JobName)
            && JobArn.ValueEquals(other.JobArn)
            && BaseModelArn.ValueEquals(other.BaseModelArn)
            && CustomizationType.ValueEquals(other.CustomizationType)
            && ModelKmsKeyArn.ValueEquals(other.ModelKmsKeyArn)
            && HyperParameters.ValueEquals(other.HyperParameters)
            && TrainingDataConfig.ValueEquals(other.TrainingDataConfig)
            && ValidationDataConfig.ValueEquals(other.ValidationDataConfig)
            && OutputDataConfig.ValueEquals(other.OutputDataConfig)
            && TrainingMetrics.ValueEquals(other.TrainingMetrics)
            && ValidationMetrics.ValueEquals(other.ValidationMetrics)
            && CreationTime.ValueEquals(other.CreationTime)
            && CustomizationConfig.ValueEquals(other.CustomizationConfig)
            && ModelStatus.ValueEquals(other.ModelStatus)
            && FailureMessage.ValueEquals(other.FailureMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelArn);
        hash.AddValue(ModelName);
        hash.AddValue(JobName);
        hash.AddValue(JobArn);
        hash.AddValue(BaseModelArn);
        hash.AddValue(CustomizationType);
        hash.AddValue(ModelKmsKeyArn);
        hash.AddValue(HyperParameters);
        hash.AddValue(TrainingDataConfig);
        hash.AddValue(ValidationDataConfig);
        hash.AddValue(OutputDataConfig);
        hash.AddValue(TrainingMetrics);
        hash.AddValue(ValidationMetrics);
        hash.AddValue(CreationTime);
        hash.AddValue(CustomizationConfig);
        hash.AddValue(ModelStatus);
        hash.AddValue(FailureMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

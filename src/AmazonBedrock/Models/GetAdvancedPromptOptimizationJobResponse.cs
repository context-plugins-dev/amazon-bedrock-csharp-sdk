using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetAdvancedPromptOptimizationJobResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the advanced prompt optimization job.
    /// </summary>
    [JsonPropertyName("jobArn")]
    public required string JobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the advanced prompt optimization job.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the advanced prompt optimization job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDescription")]
    public string? JobDescription { get; init; }

    /// <summary>
    /// The status of the advanced prompt optimization job.
    /// </summary>
    [JsonPropertyName("jobStatus")]
    public required JobStatusGetAdvancedPromptOptimizationJobResponse JobStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("inputConfig")]
    public required AdvancedPromptOptimizationInputConfig InputConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputConfig")]
    public required AdvancedPromptOptimizationOutputConfig OutputConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt the output data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    /// <summary>
    /// The time at which the advanced prompt optimization job was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The time at which the advanced prompt optimization job was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// If the job failed, a message describing the reason for the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureMessage")]
    public string? FailureMessage { get; init; }

    /// <summary>
    /// The model configurations used in the optimization job.
    /// </summary>
    [JsonPropertyName("modelConfigurations")]
    public required IReadOnlyList<ModelConfiguration> ModelConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetAdvancedPromptOptimizationJobResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobArn.ValueEquals(other.JobArn)
            && JobName.ValueEquals(other.JobName)
            && JobDescription.ValueEquals(other.JobDescription)
            && JobStatus.ValueEquals(other.JobStatus)
            && InputConfig.ValueEquals(other.InputConfig)
            && OutputConfig.ValueEquals(other.OutputConfig)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && FailureMessage.ValueEquals(other.FailureMessage)
            && ModelConfigurations.ValueEquals(other.ModelConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobArn);
        hash.AddValue(JobName);
        hash.AddValue(JobDescription);
        hash.AddValue(JobStatus);
        hash.AddValue(InputConfig);
        hash.AddValue(OutputConfig);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(FailureMessage);
        hash.AddValue(ModelConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

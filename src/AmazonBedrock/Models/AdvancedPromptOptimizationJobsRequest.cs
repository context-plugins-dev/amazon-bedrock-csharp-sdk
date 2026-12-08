using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AdvancedPromptOptimizationJobsRequest
{
    /// <summary>
    /// A name for the advanced prompt optimization job.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the advanced prompt optimization job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDescription")]
    public string? JobDescription { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request but does not return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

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
    /// The Amazon Resource Name (ARN) of the KMS key used for encrypting the output data. If not specified, the output is encrypted with an Amazon-owned KMS key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    /// <summary>
    /// Tags to associate with the advanced prompt optimization job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// A list of model configurations specifying the target models for prompt optimization. You can specify up to 5 models.
    /// </summary>
    [JsonPropertyName("modelConfigurations")]
    public required IReadOnlyList<ModelConfiguration> ModelConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AdvancedPromptOptimizationJobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobName.ValueEquals(other.JobName)
            && JobDescription.ValueEquals(other.JobDescription)
            && ClientToken.ValueEquals(other.ClientToken)
            && InputConfig.ValueEquals(other.InputConfig)
            && OutputConfig.ValueEquals(other.OutputConfig)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && Tags.ValueEquals(other.Tags)
            && ModelConfigurations.ValueEquals(other.ModelConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobName);
        hash.AddValue(JobDescription);
        hash.AddValue(ClientToken);
        hash.AddValue(InputConfig);
        hash.AddValue(OutputConfig);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(Tags);
        hash.AddValue(ModelConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

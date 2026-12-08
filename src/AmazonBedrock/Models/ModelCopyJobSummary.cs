using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ModelCopyJobSummary
{
    /// <summary>
    /// The Amazon Resoource Name (ARN) of the model copy job.
    /// </summary>
    [JsonPropertyName("jobArn")]
    public required string JobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the model copy job.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockModelCopyJobsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time that the model copy job was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the copied model.
    /// </summary>
    [JsonPropertyName("targetModelArn")]
    public required string TargetModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the copied model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetModelName")]
    public string? TargetModelName { get; init; }

    /// <summary>
    /// The unique identifier of the account that the model being copied originated from.
    /// </summary>
    [JsonPropertyName("sourceAccountId")]
    public required string SourceAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the original model being copied.
    /// </summary>
    [JsonPropertyName("sourceModelArn")]
    public required string SourceModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt the copied model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetModelKmsKeyArn")]
    public string? TargetModelKmsKeyArn { get; init; }

    /// <summary>
    /// Tags associated with the copied model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetModelTags")]
    public IReadOnlyList<Tag>? TargetModelTags { get; init; }

    /// <summary>
    /// If a model fails to be copied, a message describing why the job failed is included here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureMessage")]
    public string? FailureMessage { get; init; }

    /// <summary>
    /// The name of the original model being copied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceModelName")]
    public string? SourceModelName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModelCopyJobSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobArn.ValueEquals(other.JobArn)
            && Status.ValueEquals(other.Status)
            && CreationTime.ValueEquals(other.CreationTime)
            && TargetModelArn.ValueEquals(other.TargetModelArn)
            && TargetModelName.ValueEquals(other.TargetModelName)
            && SourceAccountId.ValueEquals(other.SourceAccountId)
            && SourceModelArn.ValueEquals(other.SourceModelArn)
            && TargetModelKmsKeyArn.ValueEquals(other.TargetModelKmsKeyArn)
            && TargetModelTags.ValueEquals(other.TargetModelTags)
            && FailureMessage.ValueEquals(other.FailureMessage)
            && SourceModelName.ValueEquals(other.SourceModelName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobArn);
        hash.AddValue(Status);
        hash.AddValue(CreationTime);
        hash.AddValue(TargetModelArn);
        hash.AddValue(TargetModelName);
        hash.AddValue(SourceAccountId);
        hash.AddValue(SourceModelArn);
        hash.AddValue(TargetModelKmsKeyArn);
        hash.AddValue(TargetModelTags);
        hash.AddValue(FailureMessage);
        hash.AddValue(SourceModelName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

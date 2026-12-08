using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ModelImportJobsRequest
{
    /// <summary>
    /// The name of the import job.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the imported model.
    /// </summary>
    [JsonPropertyName("importedModelName")]
    public required string ImportedModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the model import job.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("modelDataSource")]
    public required ModelDataSource ModelDataSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tags to attach to this import job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTags")]
    public IReadOnlyList<Tag>? JobTags { get; init; }

    /// <summary>
    /// Tags to attach to the imported model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importedModelTags")]
    public IReadOnlyList<Tag>? ImportedModelTags { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request, but does not return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConfig")]
    public VpcConfig? VpcConfig { get; init; }

    /// <summary>
    /// The imported model is encrypted at rest using this key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importedModelKmsKeyId")]
    public string? ImportedModelKmsKeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModelImportJobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobName.ValueEquals(other.JobName)
            && ImportedModelName.ValueEquals(other.ImportedModelName)
            && RoleArn.ValueEquals(other.RoleArn)
            && ModelDataSource.ValueEquals(other.ModelDataSource)
            && JobTags.ValueEquals(other.JobTags)
            && ImportedModelTags.ValueEquals(other.ImportedModelTags)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && ImportedModelKmsKeyId.ValueEquals(other.ImportedModelKmsKeyId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobName);
        hash.AddValue(ImportedModelName);
        hash.AddValue(RoleArn);
        hash.AddValue(ModelDataSource);
        hash.AddValue(JobTags);
        hash.AddValue(ImportedModelTags);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(VpcConfig);
        hash.AddValue(ImportedModelKmsKeyId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

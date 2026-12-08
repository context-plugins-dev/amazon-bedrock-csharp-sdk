using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ModelCopyJobsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the model to be copied.
    /// </summary>
    [JsonPropertyName("sourceModelArn")]
    public required string SourceModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A name for the copied model.
    /// </summary>
    [JsonPropertyName("targetModelName")]
    public required string TargetModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the KMS key that you use to encrypt the model copy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelKmsKeyId")]
    public string? ModelKmsKeyId { get; init; }

    /// <summary>
    /// Tags to associate with the target model. For more information, see Tag resources in the Amazon Bedrock User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetModelTags")]
    public IReadOnlyList<Tag>? TargetModelTags { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request, but does not return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModelCopyJobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceModelArn.ValueEquals(other.SourceModelArn)
            && TargetModelName.ValueEquals(other.TargetModelName)
            && ModelKmsKeyId.ValueEquals(other.ModelKmsKeyId)
            && TargetModelTags.ValueEquals(other.TargetModelTags)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceModelArn);
        hash.AddValue(TargetModelName);
        hash.AddValue(ModelKmsKeyId);
        hash.AddValue(TargetModelTags);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

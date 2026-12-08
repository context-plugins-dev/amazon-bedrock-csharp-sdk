using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ModelInvocationJobRequest
{
    /// <summary>
    /// A name to give the batch inference job.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the service role with permissions to carry out and manage batch inference. You can use the console to create a default service role or follow the steps at Create a service role for batch inference.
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
    /// The unique identifier of the foundation model to use for the batch inference job.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("inputDataConfig")]
    public required ModelInvocationJobInputDataConfig InputDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("outputDataConfig")]
    public required ModelInvocationJobOutputDataConfig OutputDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConfig")]
    public VpcConfig? VpcConfig { get; init; }

    /// <summary>
    /// The number of hours after which to force the batch inference job to time out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutDurationInHours")]
    public int? TimeoutDurationInHours { get; init; }

    /// <summary>
    /// Any tags to associate with the batch inference job. For more information, see Tagging Amazon Bedrock resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The invocation endpoint for ModelInvocationJob
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelInvocationType")]
    public ModelInvocationType? ModelInvocationType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModelInvocationJobRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobName.ValueEquals(other.JobName)
            && RoleArn.ValueEquals(other.RoleArn)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && ModelId.ValueEquals(other.ModelId)
            && InputDataConfig.ValueEquals(other.InputDataConfig)
            && OutputDataConfig.ValueEquals(other.OutputDataConfig)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && TimeoutDurationInHours.ValueEquals(other.TimeoutDurationInHours)
            && Tags.ValueEquals(other.Tags)
            && ModelInvocationType.ValueEquals(other.ModelInvocationType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobName);
        hash.AddValue(RoleArn);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(ModelId);
        hash.AddValue(InputDataConfig);
        hash.AddValue(OutputDataConfig);
        hash.AddValue(VpcConfig);
        hash.AddValue(TimeoutDurationInHours);
        hash.AddValue(Tags);
        hash.AddValue(ModelInvocationType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

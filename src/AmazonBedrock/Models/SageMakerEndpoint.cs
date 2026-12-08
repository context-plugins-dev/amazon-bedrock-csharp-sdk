using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SageMakerEndpoint
{
    /// <summary>
    /// The number of Amazon EC2 compute instances to deploy for initial endpoint creation.
    /// </summary>
    [JsonPropertyName("initialInstanceCount")]
    public required int InitialInstanceCount { get; init; }

    /// <summary>
    /// The Amazon EC2 compute instance type to deploy for hosting the model.
    /// </summary>
    [JsonPropertyName("instanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM role that Amazon SageMaker can assume to access model artifacts and docker image for deployment on Amazon EC2 compute instances or for batch transform jobs.
    /// </summary>
    [JsonPropertyName("executionRole")]
    public required string ExecutionRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services KMS key that Amazon SageMaker uses to encrypt data on the storage volume attached to the Amazon EC2 compute instance that hosts the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsEncryptionKey")]
    public string? KmsEncryptionKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpc")]
    public VpcConfig? Vpc { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ModelPackageArnDataSource
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the SageMaker AI model package. The ARN must be for a model package of restricted type. To use a model package ARN, you must have the sagemaker:DescribeModelPackage and sagemaker:AccessModelPackageData permissions on the model package resource.
    /// </summary>
    [JsonPropertyName("modelPackageArn")]
    public required string ModelPackageArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

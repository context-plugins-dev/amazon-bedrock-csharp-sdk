using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InvocationConfigurationInput
{
    /// <summary>
    /// The ARN of the SNS topic for job notifications.
    /// </summary>
    [JsonPropertyName("topicArn")]
    public required string TopicArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The S3 bucket name for event payload delivery.
    /// </summary>
    [JsonPropertyName("payloadDeliveryBucketName")]
    public required string PayloadDeliveryBucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

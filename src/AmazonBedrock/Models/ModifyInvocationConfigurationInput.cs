using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ModifyInvocationConfigurationInput
{
    /// <summary>
    /// The updated ARN of the SNS topic for job notifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topicArn")]
    public string? TopicArn { get; init; }

    /// <summary>
    /// The updated S3 bucket name for event payload delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payloadDeliveryBucketName")]
    public string? PayloadDeliveryBucketName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

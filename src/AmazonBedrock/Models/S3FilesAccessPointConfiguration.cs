using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record S3FilesAccessPointConfiguration
{
    /// <summary>
    /// The ARN of the S3 Files access point to mount into the AgentCore Runtime.
    /// </summary>
    [JsonPropertyName("accessPointArn")]
    public required string AccessPointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The mount path for the S3 Files access point inside the AgentCore Runtime. The path must be under /mnt with exactly one subdirectory level (for example, /mnt/data).
    /// </summary>
    [JsonPropertyName("mountPath")]
    public required string MountPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RedshiftServerlessConfiguration
{
    /// <summary>
    /// The ARN of the Amazon Redshift workgroup.
    /// </summary>
    [JsonPropertyName("workgroupArn")]
    public required string WorkgroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("authConfiguration")]
    public required RedshiftServerlessAuthConfiguration AuthConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

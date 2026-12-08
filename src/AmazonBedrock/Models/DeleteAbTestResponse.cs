using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteAbTestResponse
{
    /// <summary>
    /// The unique identifier of the deleted A/B test.
    /// </summary>
    [JsonPropertyName("abTestId")]
    public required string AbTestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the deleted A/B test.
    /// </summary>
    [JsonPropertyName("abTestArn")]
    public required string AbTestArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the A/B test deletion operation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteAbTestResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PerVariantOnlineEvaluationConfig
{
    /// <summary>
    /// The name of the variant this evaluation configuration applies to.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the online evaluation configuration for this variant.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigArn")]
    public required string OnlineEvaluationConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteOnlineEvaluationConfigResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the deleted online evaluation configuration.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigArn")]
    public required string OnlineEvaluationConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the deleted online evaluation configuration.
    /// </summary>
    [JsonPropertyName("onlineEvaluationConfigId")]
    public required string OnlineEvaluationConfigId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the online evaluation configuration deletion operation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteOnlineEvaluationConfigResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

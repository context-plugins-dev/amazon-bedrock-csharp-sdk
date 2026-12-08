using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AgentRuntimeEndpoint
{
    /// <summary>
    /// The name of the agent runtime endpoint.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The live version of the agent runtime endpoint. This is the version that is currently serving requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("liveVersion")]
    public string? LiveVersion { get; init; }

    /// <summary>
    /// The target version of the agent runtime endpoint. This is the version that the endpoint is being updated to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetVersion")]
    public string? TargetVersion { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the agent runtime endpoint.
    /// </summary>
    [JsonPropertyName("agentRuntimeEndpointArn")]
    public required string AgentRuntimeEndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the agent runtime associated with the endpoint.
    /// </summary>
    [JsonPropertyName("agentRuntimeArn")]
    public required string AgentRuntimeArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the agent runtime endpoint.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockRuntimeEndpointsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the agent runtime endpoint.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the agent runtime endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp when the agent runtime endpoint was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the agent runtime endpoint was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

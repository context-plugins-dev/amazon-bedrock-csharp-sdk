using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record HarnessEndpoint
{
    /// <summary>
    /// The ID of the harness that the endpoint belongs to.
    /// </summary>
    [JsonPropertyName("harnessId")]
    public required string HarnessId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the harness that the endpoint belongs to.
    /// </summary>
    [JsonPropertyName("harnessName")]
    public required string HarnessName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the endpoint.
    /// </summary>
    [JsonPropertyName("endpointName")]
    public required string EndpointName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the endpoint.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the endpoint.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockEndpointsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the endpoint was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the endpoint was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The harness version that the endpoint is currently serving.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("liveVersion")]
    public string? LiveVersion { get; init; }

    /// <summary>
    /// The harness version that the endpoint points to. While an update is in progress, this can differ from the live version until the endpoint finishes transitioning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetVersion")]
    public string? TargetVersion { get; init; }

    /// <summary>
    /// The description of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The reason the endpoint's last create or update operation failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

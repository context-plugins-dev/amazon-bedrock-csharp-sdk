using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ConsentPortalSource
{
    /// <summary>
    /// The identifier of the source resource. For an agentcore-gateway source, this is the gateway ID or its Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the source resource.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "agentcore-gateway";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

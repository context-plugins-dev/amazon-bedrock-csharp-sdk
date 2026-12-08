using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ApiGatewayTargetConfiguration
{
    /// <summary>
    /// The ID of the API Gateway REST API.
    /// </summary>
    [JsonPropertyName("restApiId")]
    public required string RestApiId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the stage of the REST API to add as a target.
    /// </summary>
    [JsonPropertyName("stage")]
    public required string Stage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("apiGatewayToolConfiguration")]
    public required ApiGatewayToolConfiguration ApiGatewayToolConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MarketplaceModelEndpointsRegistrationRequest
{
    /// <summary>
    /// The ARN of the model from Amazon Bedrock Marketplace that is deployed on the endpoint.
    /// </summary>
    [JsonPropertyName("modelSourceIdentifier")]
    public required string ModelSourceIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

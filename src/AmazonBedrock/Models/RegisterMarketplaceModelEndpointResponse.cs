using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RegisterMarketplaceModelEndpointResponse
{
    [JsonPropertyName("marketplaceModelEndpoint")]
    public required MarketplaceModelEndpointAmazonBedrockOperationsApi MarketplaceModelEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

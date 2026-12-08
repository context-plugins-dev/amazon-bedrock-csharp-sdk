using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the RegisterMarketplaceModelEndpoint operation.
/// </summary>
public sealed record RegisterMarketplaceModelEndpointRequest
{
    /// <summary>
    /// The ARN of the Amazon SageMaker endpoint you want to register with Amazon Bedrock Marketplace.
    /// </summary>
    public required string EndpointIdentifier { get; init; }

    public MarketplaceModelEndpointsRegistrationRequest? Body { get; init; }
}

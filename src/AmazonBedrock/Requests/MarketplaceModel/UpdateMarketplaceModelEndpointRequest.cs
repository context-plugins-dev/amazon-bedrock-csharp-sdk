using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.MarketplaceModel;

/// <summary>
/// The inputs of the UpdateMarketplaceModelEndpoint operation.
/// </summary>
public sealed record UpdateMarketplaceModelEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint you want to update.
    /// </summary>
    public required string EndpointArn { get; init; }

    public MarketplaceModelEndpointsRequestUpdateMarketplaceModelEndpoint? Body { get; init; }
}

using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.MarketplaceModel;

/// <summary>
/// The inputs of the CreateMarketplaceModelEndpoint operation.
/// </summary>
public sealed record CreateMarketplaceModelEndpointRequest
{
    public MarketplaceModelEndpointsRequest? Body { get; init; }
}

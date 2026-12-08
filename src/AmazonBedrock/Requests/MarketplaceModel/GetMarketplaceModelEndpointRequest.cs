namespace AmazonBedrock.Requests.MarketplaceModel;

/// <summary>
/// The inputs of the GetMarketplaceModelEndpoint operation.
/// </summary>
public sealed record GetMarketplaceModelEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint you want to get information about.
    /// </summary>
    public required string EndpointArn { get; init; }
}

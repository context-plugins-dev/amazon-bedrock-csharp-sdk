namespace AmazonBedrock.Requests.MarketplaceModel;

/// <summary>
/// The inputs of the DeleteMarketplaceModelEndpoint operation.
/// </summary>
public sealed record DeleteMarketplaceModelEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint you want to delete.
    /// </summary>
    public required string EndpointArn { get; init; }
}

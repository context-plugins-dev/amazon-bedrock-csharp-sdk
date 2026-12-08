namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the DeregisterMarketplaceModelEndpoint operation.
/// </summary>
public sealed record DeregisterMarketplaceModelEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint you want to deregister.
    /// </summary>
    public required string EndpointArn { get; init; }
}
